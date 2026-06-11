using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowWeapon : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private float speed = 4.5f;
    [SerializeField] private float followDistance = 0; // 플레이어와의 최소 거리
    private Vector3 offset = new Vector3(0.5f, 0.2f, 0); // 플레이어 위치에 대한 오프셋

    private void OnEnable()
    {
        transform.position = player.transform.position + offset;
    }

    private void Update()
    {
        Vector3 targetPosition = player.transform.position + offset;
        float distance = Vector3.Distance(transform.position, targetPosition);

        if (distance > followDistance)
        {
            speed = distance > 1.1f ? 5.75f : 4.5f;
            Vector3 moveDir = targetPosition - transform.position;
            transform.position += moveDir.normalized * speed * Time.deltaTime;
        }
    }
}
