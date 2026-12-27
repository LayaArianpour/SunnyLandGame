using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed =5;
    public Rigidbody2D rb;
    public float jump=5;
    private bool isgrounded=false;
    private Animator animator;
    private Vector3 rotation;
    private ScoreManager scoreManager;
    public GameObject panel;
    public GameObject fire;
    public GameObject cherryEffect;
    public GameObject camera;
    
    public float minCameraX;
    public float maxCameraX;

    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        animator=GetComponent<Animator>();
        rotation=transform.eulerAngles; //دریافت جهت بازیکن
        scoreManager=GameObject.FindGameObjectWithTag("ScoreText").GetComponent<ScoreManager>();

    }

    void Update()
    {
        float direction=Input.GetAxis("Horizontal");

        //در حال حرکت به سمت چپ یا راست بود
        if (direction != 0)
        {
            animator.SetBool("isRunning",true);
        }
        else //حرکت نکند
        {
            animator.SetBool("isRunning",false);
        }

        if (direction < 0)//چپ
        {
            transform.eulerAngles=rotation -new Vector3(0,180,0);
            transform.Translate(Vector2.right * speed *-direction * Time.deltaTime);

        }
        if (direction > 0)//راست
        {
            transform.eulerAngles=rotation;
            transform.Translate(Vector2.right * speed *direction * Time.deltaTime);
        }

        if (isgrounded == false)
        {
            animator.SetBool("isJumping",true);
        }
        else
        {
            animator.SetBool("isJumping",false);
        }

        if (Input.GetKeyDown(KeyCode.Space) && isgrounded)
        {
            rb.AddForce(Vector2.up * jump , ForceMode2D.Impulse);
            isgrounded=false;
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            isgrounded=true;
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Instantiate(fire,transform.position,Quaternion.identity); //ایجاد ابجکت برخلاف دیستروی
            FindObjectOfType<AudioManager>().Play("GameOver"); //پخش صدای باخت 
            Destroy(gameObject); // destroy froxy
            panel.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("cherry"))
        {
            scoreManager.AddScore();
            FindObjectOfType<AudioManager>().Play("Coin"); //پخش صدای دریافت ابجکت
            GameObject effect=Instantiate(cherryEffect,other.transform.position,Quaternion.identity); //ایجاد ابجکت برخلاف دیستروی
            Destroy(other.gameObject);
            Destroy(effect,0.45f);
        }
        if (other.gameObject.CompareTag("gem")) //پایان بازی
        {
            FindObjectOfType<AudioManager>().Play("Goal"); //پخش صدای پایان لول
            Destroy(other.gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1); // به صورت داینامیک به لول بعد میرسد
        }
        if (other.gameObject.CompareTag("frog"))
        {
            GameObject effect=Instantiate(fire,transform.position,Quaternion.identity); //ایجاد ابجکت برخلاف دیستروی
            //Debug.Log("fire create");
            FindObjectOfType<AudioManager>().Play("GameOver"); //پخش صدای باخت 
            panel.SetActive(true);
            Destroy(gameObject); // destroy froxy
           
        }
    }

    void LateUpdate()
    {
        Camera cam=camera.GetComponent<Camera>();

        float halfWidth=cam.orthographicSize * cam.aspect;

        float x= Mathf.Clamp(transform.position.x , minCameraX+halfWidth , maxCameraX-halfWidth);

        camera.transform.position=new Vector3(x,0,-10);
    }
    
    
}
