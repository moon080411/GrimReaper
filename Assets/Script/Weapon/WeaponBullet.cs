using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponBullet : MonoBehaviour
{
    public float speed = 5f;
    public float maxBulletRange = 5f;
    private Vector3 initialPosition;
    private Vector3 direction;

    public float rotationSpeed = 200f;
    private Vector3 initialDirection;

    private GameObject player;
    private GameObject weapon;

    private BulletPoolPush thisWeapon;

    private void Awake()
    {
        player = GameObject.Find("Player");
        weapon = player.transform.Find("Weapon").gameObject;
        thisWeapon = FindAnyObjectByType<BulletPoolPush>();
    }

    private void OnEnable()
    {
        InitializeBullet();
    }

    private void InitializeBullet()
    {
        transform.position = weapon.transform.position;
        transform.rotation = Quaternion.Euler(weapon.transform.rotation.eulerAngles.x, weapon.transform.rotation.eulerAngles.y, weapon.transform.rotation.eulerAngles.z + 45);
        initialPosition = transform.position;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        direction = (mousePosition - transform.position).normalized;
        initialDirection = direction;
    }

    private void Update()
    {
        if (direction == Vector3.zero)
        {
            direction = initialDirection;
        }

        transform.position += direction * speed * Time.deltaTime;

        if (Vector3.Distance(initialPosition, transform.position) > maxBulletRange)
        {
            RecycleBullet();
        }

        RotateBullet();
    }

    private void RotateBullet()
    {
        Quaternion rotation = Quaternion.Euler(0, 0, rotationSpeed * Time.deltaTime);
        transform.rotation = rotation * transform.rotation;
    }

    private void RecycleBullet()
    {
        thisWeapon.bulletPool.Push(gameObject);
        gameObject.SetActive(false);
    }
}