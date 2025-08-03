using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camerafollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float smooth = 0.2f;
    private void FixedUpdate()
    {
        Vector2 Xpostion = (Vector2)target.position;
        Vector2 smoothposition = Vector3.Lerp((Vector2)transform.position, Xpostion, smooth);
        transform.position = new Vector3(smoothposition.x, smoothposition.y, -10);
    }
}
