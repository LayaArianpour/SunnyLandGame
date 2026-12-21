using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed =5;
    public Rigidbody2D rb;
    public float jump=5;
    private bool isgrounded=false;
    private Animator animator;
    private Vector3 rotation;
    private ScoreManager scoreManager;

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
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("cherry"))
        {
            Destroy(other.gameObject);
            scoreManager.AddScore();
        }
        if (other.gameObject.CompareTag("gem"))
        {
            Destroy(other.gameObject);
        }
    }
    
}
