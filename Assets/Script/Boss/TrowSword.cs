using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrowSword : MonoBehaviour
{
    private GameObject player;
    public float moveSpeed = 5f;
    public float moveInterval = 2f;

    private void Awake()
    {
        player = GameObject.Find("Player");
    }

    void Start()
    {
        StartCoroutine(MoveRandomly());
    }

    IEnumerator MoveRandomly()
    {
        while (true)
        {
            float randomZ = Random.Range(-10f, 10f);

            Vector3 direction = player.transform.position - transform.position;
            direction += new Vector3(0, 0, randomZ);

            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * moveSpeed);

            Vector3 randomPosition = player.transform.position + new Vector3(randomZ, 0, 0);
            transform.position = Vector3.Lerp(transform.position, randomPosition, moveSpeed * Time.deltaTime);

            yield return null;
        }
    }
}

