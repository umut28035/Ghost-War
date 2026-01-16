using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    GameObject rocket;

    public void Start()
    {
        rocket = GameObject.Find("rocket");//rocket objesini tanýttým.
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag=="laser")//eðer tagi laser olan bir objeye deðerse bu obje yok olsun.
        {
            rocket.GetComponent<player>().killplus();//rocket objesinin içindeki player scriptinindeki killplus fonksiyonunu çalýþtr.
            Destroy(gameObject, 0.15f);//yok etme methodu.  
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "laser")//eðer tagi laser olan bir objeye deðerse bu obje yok olsun.
        {
            rocket.GetComponent<player>().killplus();//rocket objesinin içindeki player scriptinindeki killplus fonksiyonunu çalýþtr.
            Destroy(gameObject, 0.15f);//yok etme methodu.  
        }
    }
}
