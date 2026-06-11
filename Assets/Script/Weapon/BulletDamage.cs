using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    private WeaponDamage weaponDamage;
    public BulletPoolPush weapon { get; private set; }
    public int Damage { get; set; }

    private void OnEnable()
    {
        weaponDamage = GameObject.Find("Player").transform.Find("Weapon/Scythe").GetComponent<WeaponDamage>();
        weapon = GameObject.Find("Player").GetComponent<BulletPoolPush>();
        Damage = weaponDamage.Damage / 4;
    }
}
