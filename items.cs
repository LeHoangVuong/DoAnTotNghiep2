using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class items : MonoBehaviour
{
    [SerializeField] SpriteRenderer itemimagerenderer;
    [SerializeField] TextMeshProUGUI itemtextrenderer;
    private item iteminfo;
    public void Setup(item item)
    {
        iteminfo = item;
        itemimagerenderer.sprite = item.itemimage;
        itemtextrenderer.text =item.itemtext;
    }
    public void OnSelect()
    {
        itemmanager.Instance.AddItem(iteminfo);
    }
}
 