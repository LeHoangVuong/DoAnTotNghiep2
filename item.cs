using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="new item", menuName ="item")]

public class item : ScriptableObject
{
    public Sprite itemimage;
    public string itemtext;
    public itemeffect effecttype;
    public float effectvalue;
    public bool isunique;
    public int unlockwave;
}

public enum itemeffect
{
    damageup,
    hpup,
    attackspeedup,
    addgun
}