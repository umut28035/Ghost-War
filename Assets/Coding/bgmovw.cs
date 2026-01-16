using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bgmovw : MonoBehaviour
{
    public float speed, a, b;
    public void Update()
    {
        transform.Translate(0, speed * Time.deltaTime, 0);
        if (transform.position.y<=a)
        {
            transform.position = new Vector2(transform.position.x, b);
        }
    }
}
