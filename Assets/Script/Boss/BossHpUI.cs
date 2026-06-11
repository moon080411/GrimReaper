using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHpUI : MonoBehaviour
{
    public Slider hpbar;
    [SerializeField] TextMeshProUGUI textMeshPro;
    [SerializeField] Enemy bossHp;
    private float maxHp;
    private float currenthp;

    void Update()
    {
        maxHp = bossHp.maxhp;
        currenthp = bossHp.hp;
        hpbar.value = currenthp / maxHp;
        textMeshPro.text = $"{currenthp}/{maxHp}";
    }
}
