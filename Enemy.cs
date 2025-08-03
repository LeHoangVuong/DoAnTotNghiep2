using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected int maxhealth = 5;
    [SerializeField] protected int maxdamage = 2;
    [SerializeField] protected float speed = 4f;
    protected int currenthealth;
    protected int damage;
    protected Animator anim;
    protected Transform target;
    [SerializeField] protected bool isBoss = false;
    public bool IsBoss => isBoss;
    protected virtual void Start()
    {
        int wave = Wavemanager.Instance.Currentwave();
        float multiplier = 1 + (wave - 1) * 0.4f;

        currenthealth = Mathf.RoundToInt(maxhealth * multiplier);
        damage = Mathf.RoundToInt(maxdamage * multiplier);

        target = GameObject.Find("Player").transform;
        anim = GetComponent<Animator>();
    }
    protected virtual void Update()
    {

        if (target != null)
        {
            Vector3 direction = target.position - transform.position;
            direction.Normalize();
            transform.position += direction * speed * Time.deltaTime;
            var playerright = target.position.x > transform.position.x;
            transform.localScale = new Vector2(playerright ? 1 : -1, 1);

        }
    }
    public int takedamage()
    {
        return damage;
    }

    public virtual void hit(int damage)
    {
        currenthealth -= damage;
        anim.SetTrigger("hit");
        audiomanager.Instance.PlayHit();
        if (currenthealth <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
        Destroy(gameObject);
    }
}
