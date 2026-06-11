using System;
using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    GameObject Player;
    private float attack1Radius = 2.5f;
    private float followRadius = 5f;
    private float attack3Radius = 7f / 11 * 5;
    private float attack4Radius = 7.5f;

    public bool attacked = false;
    private bool attack1Cool = false;
    private bool attack2Cool = false;
    private bool attack3Cool = false;
    private bool attack4Cool = false;

    float allCool = 1;
    float Cool1 = 3;
    float Cool2 = 6f;
    float Cool3 = 5;
    float Cool4 = 7.5f;

    GameObject bossSword;
    GameObject followWeapon;

    SwordAttack swordAttack;
    FollowSowrd followAttack;
    SwingAttack swingAttack;
    Enemy enemy;
    SwordSpawned swordSpawned;

    private void Awake()
    {
        bossSword = transform.Find("Weapon").gameObject;
        followWeapon = GameObject.Find("FollowWeapon");

        swingAttack = GetComponentInChildren<SwingAttack>();
        swordAttack = bossSword.GetComponent<SwordAttack>();
        followAttack = followWeapon.GetComponent<FollowSowrd>();
        Player = GameObject.Find("Player");
        followWeapon.SetActive(false);
        enemy = GetComponent<Enemy>();
        swordSpawned = transform.Find("BossAttack").gameObject.GetComponent<SwordSpawned>();
    }

    private void Update()
    {
        if (!enemy.iTime)
        {
            if (enemy.nowpaze == 2)
            {
                attack1Radius = 3;
                attack3Radius = 7;
                attack4Radius = 8.25f;
            }
            float distance = Vector3.Distance(transform.position, Player.transform.position);
            if (!attacked && !attack2Cool && enemy.hp <= enemy.maxhp / 2 && distance >= followRadius)
            {
                StartCoroutine(AttackPlayer2());
                StartCoroutine(StopFollowWeapon());
            }
            else if (!attacked && !attack1Cool && distance <= attack1Radius)
            {
                bossSword.SetActive(true);
                StartCoroutine(AttackPlayer1());
            }
            else if (!attacked && !attack3Cool && distance <= attack3Radius)
            {
                StartCoroutine(AttackPlayer3());
            }
            else if (!attacked && !attack4Cool && distance >= attack4Radius)
            {
                StartCoroutine(AttackPlayer4());
                StartCoroutine(Player4Attack());
            }
        }
    }
    IEnumerator AttackPlayer4()
    {
        attacked = true;
        yield return new WaitForSeconds(2);
        attacked = false;
    }

    IEnumerator Player4Attack()
    {
        attack4Cool = true;
        yield return StartCoroutine(swordSpawned.SpawnSwords());
        yield return new WaitForSeconds(Cool4);
        attack4Cool = false;
    }

    IEnumerator AttackPlayer3()
    {
        attacked = true;
        attack3Cool = true;
        yield return StartCoroutine(swingAttack.SwingCombo());
        yield return new WaitForSeconds(allCool);
        attacked = false;
        yield return new WaitForSeconds(Cool3);
        attack3Cool = false;
    }

    IEnumerator AttackPlayer1()
    {
        attacked = true;
        attack1Cool = true;
        yield return StartCoroutine(swordAttack.SwingWeapon());
        yield return new WaitForSeconds(allCool);
        attacked = false;
        yield return new WaitForSeconds(Cool1);
        attack1Cool = false;
    }

    IEnumerator AttackPlayer2()
    {
        attacked = true;
        yield return new WaitForSeconds(allCool);
        attacked = false;
    }

    IEnumerator StopFollowWeapon()
    {
        followWeapon.SetActive(true);
        attack2Cool = true;
        yield return StartCoroutine(followAttack.FollowedSword());
        followWeapon.SetActive(false);
        yield return new WaitForSeconds(Cool2);
        attack2Cool = false;
    }
}
