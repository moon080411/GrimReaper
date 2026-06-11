using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRenderer : MonoBehaviour
{
    private SpriteRenderer sprite;
    private GameObject Player;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        Player = GameObject.Find("Player");
    }

    private void Update()
    {
        FaceDirection();
    }

    public void FaceDirection()
    {
        sprite.flipX = transform.position.x > Player.transform.position.x;
    }
}
