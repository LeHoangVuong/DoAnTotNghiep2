using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Wavemanager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timetext;
    [SerializeField] TextMeshProUGUI wavetext;
    [SerializeField] private GameObject bossprefab;
    public static Wavemanager Instance;
    bool waverunning = true;
    public int Currentwave() => currentwave;
    int currentwave = 0;
    protected int currentwavetime;
    private void Awake()
    {
        if (Instance == null) Instance = this;
    }
    private void Start()
    {
        startnewwave();
        timetext.text = "30";
        wavetext.text = "Wave: 1";
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) startnewwave();// test wave
        if (Input.GetKeyDown(KeyCode.U)) itemmanager.Instance.OpenItemSelection();// test items

    }
    void SpawnBoss()
    {
        Instantiate(bossprefab, Vector3.zero, Quaternion.identity);
    }
    public void bossdie()
    {
        waverunning = false;
        currentwavetime = 30;
        timetext.text = currentwavetime.ToString();
        wavecomplete();
    }
    public bool Waverunning() => waverunning;
    private void startnewwave()
    {
        StopAllCoroutines();
        currentwave++;
        if (currentwave == 20)
        {
            wavetext.text = " Boss ";
            timetext.text = "Warning";
            SpawnBoss();
            return;
        }
        waverunning = true;
        GameObject.Find("Player").GetComponent<Player>().SendMessage("heal", 9999);
        currentwavetime = 30;
        wavetext.text = "Wave:" + currentwave;
        Enemymanager.instance.speedspawn(currentwave);
        StartCoroutine(wavetime());
    }
    IEnumerator wavetime()
    {
        while (waverunning)
        {
            yield return new WaitForSeconds(1f);
            currentwavetime--;
            timetext.text =  currentwavetime.ToString();
            if (currentwavetime <= 0)
                wavecomplete();
        }
        yield return null;
    }
    private void wavecomplete()
    {
        StopAllCoroutines();
        Enemymanager.instance.deleteenemy();
        waverunning = false;
        currentwavetime = 30;
        timetext.text = currentwavetime.ToString();
        if (currentwave >= 20)
        {
            Time.timeScale = 0f;
            Gamemanager.instance.winpanel();
        }
        else
        {
            Time.timeScale = 0f;
            itemmanager.Instance.OpenItemSelection();
        }
    }
}
