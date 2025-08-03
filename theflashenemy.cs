using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class theflashenemy : Enemy
{
    public bool theflash;
    public float distancetheflash = 5f;
    public float theflashspeed = 12f;
    public float preparetime = 2f;
    bool currenttheflash = false;
    bool preparing = false;

    protected override void Start()
    {
        base.Start();
    }
    protected override void Update()
    {
        if (preparing) return;
        base.Update();
        if (theflash && !currenttheflash && Vector2.Distance(transform.position, target.position) < distancetheflash)
        {
            preparing = true;
            Invoke("starttheflash", preparetime);
        }
    }
    void starttheflash()
    {
        preparing = false;
        currenttheflash = true;
        speed = theflashspeed;
    }
}
