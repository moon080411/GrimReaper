using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttacked : MonoBehaviour
{
    EnemyDamage ED;
    PlayerHp playerHp;
    

    void Start()
    {
        ED = GetComponent<EnemyDamage>();
        playerHp = FindObjectOfType<PlayerHp>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player")&&!playerHp.noDmgTime)
        {
            print("?");
            playerHp.noDmgTime = true;
            playerHp.OnAttacked();
            playerHp.Hp -= ED.Damage;
        }
    }

}