using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gunmanager : MonoBehaviour
{
    [SerializeField] GameObject gunprefab;
    Transform player;
    List<Vector2> gunposition = new List<Vector2>();
    public static Gunmanager instance { get; private set; }
    int spawngun = 0;
    public int SpawnCount => spawngun;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    public void Start()
    {
        player = GameObject.Find("Player").transform;
        gunposition.Add(new Vector2(0.8f, 0.8f));
        gunposition.Add(new Vector2(-0.8f, 0.8f));
        gunposition.Add(new Vector2(-1f, 0f));
        gunposition.Add(new Vector2(1f, 0f));
        gunposition.Add(new Vector2(-0.8f, -0.8f));
        gunposition.Add(new Vector2(0.8f, -0.8f));
        addgun();
    }
    void Update()
    {
       // if (Input.GetKeyDown(KeyCode.G)) addgun();// test gun
    }
    public void addgun()
    {
        if (spawngun >= gunposition.Count)
        {
            return;
        }

        var gunpos = gunposition[spawngun];
        var newgun = Instantiate(gunprefab, gunpos, Quaternion.identity);
        newgun.GetComponent<Gun>().SetOffset(gunpos);
        spawngun++;
    }

}