using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isDashing = false;
    private float dashSpeed = 20f;
    private float dashDuration = 0.2f;
    private float dashTimer = 0f;
    private Vector2 dashDirection;
    private SpriteRenderer spriteRenderer;

    private float dashCool = 5;
    private bool dashCooling = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing&&!dashCooling)
        {
            StartDashing();
        }

        if (isDashing&&!dashCooling)
        {
            Dash();
            StartCoroutine(CoolCheck());
        }
    }

    private void StartDashing()
    {
        isDashing = true;
        dashTimer = 0f;

        dashDirection = spriteRenderer.flipX ? Vector2.left : Vector2.right;
    }

    private void Dash()
    {
        rb.velocity = dashDirection * dashSpeed;

        dashTimer += Time.deltaTime;
        if (dashTimer >= dashDuration)
        {
            StopDashing();
        }
    }

    private void StopDashing()
    {
        isDashing = false;
        rb.velocity = Vector2.zero;
    }

    IEnumerator CoolCheck()
    {
        dashCooling = true;
        yield return new WaitForSeconds(dashCool);
        dashCooling = false;
    }
}
