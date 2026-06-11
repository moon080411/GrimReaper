using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WeaponAttack : MonoBehaviour
{
    WeaponDamage weapon;
    BulletDamage bullet;

    public bool ha = true;

    private void Awake()
    {
        weapon = GetComponent<WeaponDamage>();
        bullet = GetComponent<BulletDamage>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (weapon != null && ha && !enemy.iTime)
            {
                ha = false;
                enemy.hp -= weapon.Damage;
            }

            if (bullet != null && !enemy.iTime)
            {
                enemy.hp -= bullet.Damage;
                bullet.weapon.bulletPool.Push(gameObject);
                gameObject.SetActive(false);
            }
            else if (bullet != null)
            {
                bullet.weapon.bulletPool.Push(gameObject);
                gameObject.SetActive(false);
            }
        }
    }
}