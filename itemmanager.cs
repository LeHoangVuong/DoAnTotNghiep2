using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemmanager : MonoBehaviour
{
    [SerializeField] GameObject itemselectionui;
    [SerializeField] GameObject itemprefab;
    [SerializeField] Transform itempositionone;
    [SerializeField] Transform itempositiontwo;
    [SerializeField] Transform itempositionthree;
    [SerializeField] List<item> deck;
    GameObject itemone, itemtwo, itemthree;
    List<item> readyselectitem = new List<item>();
    public static itemmanager Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    void Start()
    {
        //randomitem(); // test items
    }
    void randomitem()
    {
        if (itemone != null) Destroy(itemone);
        if (itemtwo != null) Destroy(itemtwo);
        if (itemthree != null) Destroy(itemthree);
        List<item> selectitem = new List<item>();
        List<item> availableitem = new List<item>(deck);
        availableitem.RemoveAll(item => (item.isunique && readyselectitem.Contains(item)) ||
        (item.effecttype == itemeffect.addgun && Gunmanager.instance.SpawnCount >= 6) ||
        (item.unlockwave > Wavemanager.Instance.Currentwave()));
        if (availableitem.Count < 3)
        {
            return;
        }
        while (selectitem.Count < 3)
        {
            item randomitem = availableitem[Random.Range(0, availableitem.Count)];
            if (!selectitem.Contains(randomitem))
            {
                selectitem.Add(randomitem);
            }
        }
        itemone = instantiateitem(selectitem[0], itempositionone);
        itemtwo = instantiateitem(selectitem[1], itempositiontwo);
        itemthree = instantiateitem(selectitem[2], itempositionthree);
    }
    GameObject instantiateitem(item item, Transform position)
    {
        GameObject itemgo =Instantiate(itemprefab, position.position, Quaternion.identity, position);
        itemgo.transform.localScale = Vector3.one * 200f;
        items items = itemgo.GetComponent <items>();
        items.Setup(item);
        return itemgo;
    }
    public void AddItem(item item)
    {
        readyselectitem.Add(item);
        ApplyEffectToPlayer(item);
        CloseItemSelection();
        Time.timeScale = 1f;
        Wavemanager.Instance.SendMessage("startnewwave"); // goi khong can public
    }
    public void OpenItemSelection()
    {
        itemselectionui.SetActive(true);
        randomitem();
        Time.timeScale = 0f;
    }
    public void CloseItemSelection()
    {
        itemselectionui.SetActive(false);
    }
    void ApplyEffectToPlayer(item item)
    {
        Player player = FindObjectOfType<Player>();
        if (player == null) return;

        switch (item.effecttype)
        {
            case itemeffect.damageup:
                player.AddDamage(item.effectvalue);
                break;
            case itemeffect.hpup:
                player.AddMaxHP(item.effectvalue);
                break;
            case itemeffect.attackspeedup:
                player.AddAttackSpeed(item.effectvalue);
                break;
            case itemeffect.addgun:
                FindObjectOfType<Gunmanager>().addgun();
                break;
        }
    }
}
