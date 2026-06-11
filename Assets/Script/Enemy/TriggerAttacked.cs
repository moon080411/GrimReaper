using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerAttacked : MonoBehaviour
{
    EnemyDamage ED;
    PlayerHp playerHp;


    void Start()
    {
        ED = GetComponent<EnemyDamage>();
        playerHp = FindObjectOfType<PlayerHp>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !playerHp.noDmgTime)
        {
            playerHp.noDmgTime = true;
            playerHp.OnAttacked();
            playerHp.Hp -= ED.Damage;
        }
    }
}
