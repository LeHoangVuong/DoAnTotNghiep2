using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hpenemy : Enemy
{
    [SerializeField] private int customhealth = 50;
    [SerializeField] private float customspeed = 1.5f;

    protected override void Start()
    {
        base.Start();
        maxhealth = customhealth;
        speed = customspeed;
    }
}
