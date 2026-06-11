using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5;
    [SerializeField] private float jumpPower = 10;

    private AgentInput agentInput;
    public Rigidbody2D rd;

    private void Awake()
    {
        agentInput = GetComponent<AgentInput>();
        rd = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 velocity = new Vector2(agentInput.moveDir.x * moveSpeed, rd.velocity.y);
        rd.velocity = velocity;
    }

    public void Jump()
    {
        rd.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }
}
