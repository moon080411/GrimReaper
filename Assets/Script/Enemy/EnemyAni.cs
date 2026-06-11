using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAni : MonoBehaviour
{
    private Animator animator;
    private Vector3 previousPosition;
    private float movementThreshold = 0.02f;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        previousPosition = transform.position;
    }
    private void Update()
    {
        float distanceMoved = Vector3.Distance(transform.position, previousPosition);
        bool isWalking = distanceMoved > movementThreshold;
        animator.SetBool("Is_Walking", isWalking);
        previousPosition = transform.position;
    }
}
