using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss1 : Enemy
{
    [SerializeField] private int bossHealth = 200;
    [SerializeField] private float bossSpeed = 2f;
    [SerializeField] private int bossDamage = 20;
    protected override void Start()
    {
        maxhealth = bossHealth;
        speed = bossSpeed;
        damage = bossDamage;
        currenthealth = bossHealth;
        anim = GetComponent<Animator>();
        target = GameObject.Find("Player").transform;
    }

    public override void hit(int damage)
    {
        currenthealth -= damage;
        anim.SetTrigger("hit");
        audiomanager.Instance.PlayHit();
        if (currenthealth <= 0)
        {
            Destroy(gameObject);
            Wavemanager.Instance.bossdie();
        }
    }
}
