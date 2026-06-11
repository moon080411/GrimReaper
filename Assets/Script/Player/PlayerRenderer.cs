using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRenderer : MonoBehaviour
{
    public SpriteRenderer sprite;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Update logic can be added here if needed.
    }

    public void FaceDirection(Vector2 mousePos)
    {
        sprite.flipX = transform.position.x > mousePos.x;
    }
}
