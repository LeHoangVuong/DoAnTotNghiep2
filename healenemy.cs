using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class healenemy : Enemy
{
    public int healnumber = 2;
    public override void hit(int damage)
    {
        base.hit(damage);
        if (currenthealth <= 0)
        {
            healplayer();
        }
    }
    void healplayer()
    {
        Player player = GameObject.FindObjectOfType<Player>();
        if (player != null)
        {
            player.heal(healnumber);
        }
    }
}
