using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float Damage {  get; private set; }
    [SerializeField]float damage=10;
    private void Start()
    {
        Damage = damage;
    }
}
