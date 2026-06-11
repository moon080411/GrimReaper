using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordMove : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;
    public bool isMoving = false;
    Vector3 moveDirection;

    static public int count=0;

    SwordSpawned swordSpawned;

    private void Awake()
    {
        swordSpawned = GetComponentInParent<SwordSpawned>();
    }
    private void OnEnable()
    {
        count++;
    }
    private void OnDisable()
    {
        count--;
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void StartMoving()
    {
        isMoving = true;
    }
    private void Update()
    {
        moveDirection = (transform.right + transform.up).normalized;
    }

    private void FixedUpdate()
    {
        if (isMoving)
        {
            rb.velocity = moveDirection * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall"))
        {
            StartCoroutine(StopMoving());
        }
    }
    IEnumerator StopMoving()
    {
        isMoving = false;
        rb.velocity = Vector2.zero;
        yield return null;

        transform.localPosition = new Vector3(0, 4, 0);
        transform.parent.localRotation = Quaternion.Euler(transform.parent.rotation.eulerAngles.x, transform.parent.rotation.eulerAngles.y, 0);

        transform.parent.gameObject.SetActive(false);
    }
    private void OnDestroy()
    {
        count = 0;
    }
}

