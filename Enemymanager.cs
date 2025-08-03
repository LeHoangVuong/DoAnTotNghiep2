using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemymanager : MonoBehaviour
{
    [SerializeField] GameObject enemyprefab;
    [SerializeField] GameObject theflashprefab;
    [SerializeField] GameObject healenemyprefab;
    [SerializeField] GameObject hpenemyprefab;
    [SerializeField] float timespawn = 1f;
    float currenttimespawn;
    Transform enemyparent;
    public static Enemymanager instance;
    private void Awake()
    {
        if (instance == null) instance = this;
    }
    private void Start()
    {
        enemyparent = GameObject.Find("Enemy").transform;
    }
    private void Update()
    {
        if (!Wavemanager.Instance.Waverunning()) return;
        currenttimespawn -= Time.deltaTime;
        if (currenttimespawn <= 0)
        {
            spawnenemy();
            currenttimespawn = timespawn; 
        }
    }
    Vector2 randomposition()
    {
        return new Vector2(Random.Range(-16,16), Random.Range(-16,16));
    }
    void spawnenemy()
    {
        var rate = Random.Range(0, 100);
        GameObject enemytype;

        if (Wavemanager.Instance.Currentwave() >= 6)
        {
            if (rate < 50)
                enemytype = hpenemyprefab;
            else if (rate < 10)
                enemytype = theflashprefab;
            else if (rate < 20)
                enemytype = healenemyprefab;
            else
                enemytype = enemyprefab;
        }
        else
        {
            if (rate < 10)
                enemytype = healenemyprefab;
            else if (rate < 40)
                enemytype = theflashprefab;
            else
                enemytype = enemyprefab;
        }
        var X = Instantiate(enemytype, randomposition(), Quaternion.identity);
        X.transform.SetParent(enemyparent);
    }
    public void deleteenemy()
    {
        foreach (Transform X in enemyparent)
            Destroy(X.gameObject);
    }
    public void speedspawn(int wave)
    {
        timespawn = Mathf.Max(2f - (wave - 1) * 0.05f, 0.5f);
    }
}
