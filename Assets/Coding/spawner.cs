using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public float width,time;// kullanmak için gerekli deðiþkenlerimi atýyorum.
    public GameObject ghost;//spawnlayacaðým objeyi yani enemyi tanýtýyorum.

    public void Update()
    {
        if (time>=1.5f)// eðer time 1.5 olursa;
        {
            time = 0;//time ý sýfýrla ki tekrar 1.5 olabilsin ki spawn fonskiyonunu çalýþtýrabilsin.
            spawn();//spawn fonskiyonunu çalýþtýr.
        }
        else//eðer time 1.5 den küçükse yani sýfýrsa
        {
            time += Time.deltaTime;//time normal zaman parametreisnde arttýr.
        }
    }
    public void spawn()//spawn sisteminin çalýþacaðý fonskiyon
    {
        float rastPos = Random.Range(-width, width);//random bir aralýk belirle 
        GameObject enemy = Instantiate(ghost, new Vector2(rastPos, 12), Quaternion.identity);//ghost objesini x eksinde belirttiðim random aralýkta oluþtur ama y ekseninde hep 12 olsun.
        
    }
}
