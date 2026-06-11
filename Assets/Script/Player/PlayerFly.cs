using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFly : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isFlying = false;
    private float flyForce = 5f;
    private Animator animator;
    private AgentInput agentInput;
    private PlayerMovement pm;
    private float flyTime = 0f;
    private float maxFlyTime = 2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        agentInput = GetComponent<AgentInput>();
        pm = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isFlying)
        {
            StartFlying();
        }

        if (Input.GetKeyUp(KeyCode.Space) || flyTime >= maxFlyTime)
        {
            StopFlying();
        }

        animator.SetBool("Is_Walking", Mathf.Abs(pm.rd.velocity.x) > 0.02f);

        if (isFlying)
        {
            flyTime += Time.deltaTime;
        }
    }

    private void StartFlying()
    {
        isFlying = true;
        rb.gravityScale = 0;
        animator.SetBool("Is_Jumping", true);
    }

    private void FixedUpdate()
    {
        if (isFlying)
        {
            float moveHorizontal = Input.GetAxis("Horizontal");
            rb.velocity = new Vector2(moveHorizontal, 1) * flyForce;

            if (rb.velocity.y < 0)
            {
                rb.velocity += Vector2.up * Physics2D.gravity.y * (flyForce - 1) * Time.deltaTime;
            }
        }
    }

    public void StopFlying()
    {
        isFlying = false;
        rb.gravityScale = 1;
    }

    public void GroudDown()
    {
        flyTime = 0;
    }
}

