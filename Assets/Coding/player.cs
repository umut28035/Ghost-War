using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;// sahne yönetimi için sahne kütüphanesini ekledim.
using UnityEngine.UI;// text parametresini kullanabilmek için uý kütüphanesini ekledim

public class player : MonoBehaviour
{
    Rigidbody2D rb;// objenin rigidbodysine eriþmek için öncelikle tanýttým.
    public GameObject laser;// spawnlayacaðým objeyi tanýttým.
    public Transform slot;//objeyi spawnlayacaðým yeri tanýttým.
    public float speed,bulletspeed;// hareket ettirmek için gerekli deðiþkenleri tanýttým.
    public int kill;//kill sayýmý tutucak deðiþkeni tanýtýyorum.
    public Text kill_text;//oyunda kullanýcýya göstereceðim yazýyý tanýttým.
    public bool isDead;// ölüp ölmediðimi kontrol etmek için bir bool deðiþkenþ eklliyorum.
    public GameObject deadScreen;// öldüðümüzde çýkýcak olan ölüm ekraný.

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();// rigidbody componetim artýk rb demek.
        kill= 0;
        kill_text.text = kill.ToString();//killi texte bastýr.
    }

    public void Update()
    {
        //tuþ hareket kodlarým
        #region key 
        if (Input.GetKeyDown(KeyCode.A))
        {
            rb.velocity = new Vector2(-speed, 0);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            rb.velocity = new Vector2(speed, 0);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            shoot();
        }
        #endregion

        if (transform.position.x>6)
        {
            transform.position = new Vector2(-6, transform.position.y);
        }
        if (transform.position.x<-6)
        {
            transform.position=new Vector2(6, transform.position.y);
        }
        if (isDead==true)//isdead eðer true ise.
        {
            deadScreen.SetActive(true);//ölüm ekranýný aktif et.
            Time.timeScale = 0;
        }
        else// false ise 
        {
            deadScreen.SetActive(false);//no aktif et.
            Time.timeScale = 1;
        }


    }

    public void rightMove(int button)
    {
        if (button==1)//butona basýldýðýnda þu fonksiyon çalýþsýn;
        {
            rb.velocity = new Vector2(speed, 0);//rigidbody'nin içerisindeki velocity parametresini kullanark speed deðiþkeni kadar x ekseni üzerinde hareket et, y ekseninde dur.
        }
        else
        {
            rb.velocity=new Vector2(0, 0);//eðer butona basýlmýyorsa x ve y eksenlerindeki hareket sýfýrlansýn.
        } 
    }

    public void leftMove(int button)
    {
        if (button == 1)
        {
            rb.velocity = new Vector2(-speed, 0);//rigidbody'nin içerisindeki velocity parametresini kullanark -speed deðiþkeni kadar x ekseni üzerinde hareket et, y ekseninde dur.
        }
        else
        {
            rb.velocity = new Vector2(0, 0);//eðer butona basýlmýyorsa x ve y eksenlerindeki hareket sýfýrlansýn.
        }
    }

    public void shoot()// ateþ etme fonksiyonu
    {
        GameObject bullet = Instantiate(laser, slot.position, Quaternion.identity);//sýralama olarak þöyle; laser objesini oluþtur, slot'un posizyonunda oluþtur, kendi rotasyonunu kullanabilir.
        bullet.GetComponent<Rigidbody2D>().velocity = new Vector2(0, bulletspeed);// oluþturduðum bulletin rigidbodysindeki velocity ye ulaþ ve y ekseninde bulletspeed kadar hareket ettir.
    }

    public void killplus()
    {
        kill++;// kill'i 1 arttýr.
        kill_text.text = kill.ToString();//killi texte bastýr.
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag=="Finish")// finis tagli bir objeye deðerse 
        {
            isDead = true;//isdead true olsun.
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Finish")// finis tagli bir objeye deðerse 
        {
            isDead = true;//isdead true olsun.
        }
    }

    public void restart()
    {
        SceneManager.LoadScene(0);//sýfýrncý sahneyi yükle.
    }
}
