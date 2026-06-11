using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    GameObject Player;
    private float Radius = 7;
    private float speed=3.95f;
    private void Awake()
    {
        Player = GameObject.Find("Player");
    }
    private void Update()
    {
            Vector3 direction = Player.transform.position - transform.position;
            float sqrDistance = direction.sqrMagnitude;

            if (sqrDistance <= Radius * Radius)
            {
                Vector3 move = direction.normalized * speed * Time.deltaTime;
                transform.position += move;
            }
    }
}
