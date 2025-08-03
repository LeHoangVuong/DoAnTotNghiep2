using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI healthtext;
    [SerializeField] Slider hpSlider;
    [SerializeField] float damage = 1f;
    [SerializeField] float attackspeed = 1f;
    [SerializeField] float movespeed = 6;
    public float Damage => damage;
    public float AttackSpeed => attackspeed;

    Animator anim;
    Rigidbody2D rb;

    int maxhealth = 10;
    int currenthealth;

    bool dead = false;
    float movex, movey;
    Vector2 movement;

    int facing = 1;
    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currenthealth = maxhealth;
        healthtext.text = $"{currenthealth} / {maxhealth}";

        if (hpSlider != null)
        {
            hpSlider.maxValue = maxhealth;
            hpSlider.value = currenthealth;
        }
    }
    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (dead)
        {
            movement = Vector2.zero;
            anim.SetFloat("velocity", 0);
            return;
        }
        movex = Input.GetAxisRaw("Horizontal");
        movey = Input.GetAxisRaw("Vertical");
        movement = new Vector2 (movex, movey).normalized;
        anim.SetFloat("velocity", movement.magnitude);
        
        if(movement.x != 0)
            facing = movement.x > 0 ? 1 : -1;
        transform.localScale = new Vector2(facing, 1);
    }
    private void FixedUpdate()
    {
        rb.velocity = movement * movespeed;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy != null)
        {
            hit(enemy.takedamage());
            if (!enemy.IsBoss) enemy.Die();
        }
    }
    protected void hit(int damage)
    {
        anim.SetTrigger("hit");
        currenthealth -= damage;
        currenthealth = Mathf.Clamp(currenthealth, 0, maxhealth);
        healthtext.text = Mathf.Clamp(currenthealth, 0 , maxhealth).ToString();
        healthtext.text = $"{currenthealth} / {maxhealth}";
        if (hpSlider != null)
            hpSlider.value = currenthealth;
        if (currenthealth == 0)
        {
            die();
        }
    }
    void die()
    {
        dead = true;
        Gamemanager.instance.Gameover();
    }
    public void heal(int amount)
    {
        if (dead) return;

        currenthealth += amount;
        currenthealth = Mathf.Clamp(currenthealth, 0, maxhealth);
        healthtext.text = $"{currenthealth} / {maxhealth}";
        if (hpSlider != null)
            hpSlider.value = currenthealth;
    }
    public void AddDamage(float value)
    {
        damage += value;
    }
    public void AddAttackSpeed(float value)
    {
        attackspeed += value;
    }
    public void AddMaxHP(float value)
    {
        maxhealth += (int)value;
        currenthealth += (int)value;
        currenthealth = Mathf.Clamp(currenthealth, 0, maxhealth);

        healthtext.text = $"{currenthealth} / {maxhealth}";
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxhealth;
            hpSlider.value = currenthealth;
        }
    }
}
