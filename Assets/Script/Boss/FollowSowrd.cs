using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowSowrd : MonoBehaviour
{
    GameObject boss;
    GameObject player;
    Vector3 playerDistance;
    float speed = 7.5f;
    Rigidbody2D rb;
    float moveEnd = 10;
    private Vector3 initialPosition;

    Enemy enemy;

    int ha = 0;
    int pazeHa = 5;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boss = GameObject.Find("Boss");
        player = GameObject.Find("Player");
        enemy = boss.GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        transform.position = boss.transform.position;
        if (enemy.nowpaze == 2)
        {
            pazeHa = 10;
        }
    }

    public IEnumerator FollowedSword()
    {
        initialPosition = transform.position;
        playerDistance = (player.transform.position - transform.position).normalized * speed;
        Vector3 direction = player.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 45);

        while (ha <= pazeHa)
        {
            rb.velocity = playerDistance;

            if (Vector3.Distance(initialPosition, transform.position) > moveEnd)
            {
                rb.velocity = Vector2.zero;
                yield return new WaitForSeconds(0.01f);
                ha++;
                initialPosition = transform.position;
                playerDistance = (player.transform.position - transform.position).normalized * speed;
                direction = player.transform.position - transform.position;
                angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle - 45);
            }

            yield return null;
        }
        ha = 0;
    }
}
