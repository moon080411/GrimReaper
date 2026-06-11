using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUi : MonoBehaviour
{
    public Slider hpbar;
    [SerializeField]PlayerHp playerHp;
    [SerializeField]WeaponDamage weaponDamage;
    [SerializeField] TextMeshProUGUI textMeshPro;
    [SerializeField] TextMeshProUGUI Damage;
    private float maxHp;
    private float currenthp;

    void Update()
    {
        maxHp = playerHp.maxHp;
        currenthp = playerHp.Hp;
        hpbar.value = currenthp / maxHp;
        textMeshPro.text = $"{currenthp}/{maxHp}";
        Damage.text = $"Damage:{weaponDamage.Damage}";
    }
}
