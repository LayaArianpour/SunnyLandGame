using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed=3f;
    public float link=10f;
    private float leftPoint;
    private float rightPoint;
    private int direction=-1;

    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer=GetComponent<SpriteRenderer>();
        float startPosition=transform.position.x;

        leftPoint=startPosition-link;
        rightPoint=startPosition;

        spriteRenderer.flipX=false;
    }

    void Update()
    {
        Vector3 position=transform.position;
        position.x+= direction * speed * Time.deltaTime;

        if (position.x <= leftPoint)
        {
            position.x = leftPoint;
            direction=1;
            spriteRenderer.flipX=true;

        }
        else if (position.x >= rightPoint)
        {
            position.x = rightPoint;
            direction=-1;
            spriteRenderer.flipX=false;

        }

        transform.position=position;

    }
}
