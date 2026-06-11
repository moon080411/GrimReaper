using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSP : MonoBehaviour
{
    AgentInput agentInput;
    SpriteRenderer spriteRenderer;

    private void Awake()
    {
        agentInput = GetComponentInParent<AgentInput>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        agentInput.OnSpecialAttack1 += ColorChange;
    }
    private void ColorChange()
    {
        spriteRenderer.color = Color.black;
    }
}
