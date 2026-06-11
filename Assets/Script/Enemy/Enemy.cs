using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    public float hp = 100f;
    public float maxhp = 100f;
    PlayerHp playerHp;
    PlayerRenderer playerRenderer;
    private Color originalColor;
    public float flashDuration = 0.1f;
    [SerializeField] private int _paze = 1;
    public int nowpaze = 1;
    [SerializeField] float upMax = 50;
    [SerializeField] int upDamege = 2;
    [SerializeField] GameObject Clear;

    public bool iTime = false;
    public int paze
    {
        get { return _paze; }
        set { _paze = value; }
    }
    [SerializeField] float[] pazeHp;
    [SerializeField] bool hpRegenMotion = false;

    WeaponDamage weaponDamage;

    private void Awake()
    {
        playerHp = FindObjectOfType<PlayerHp>();
        playerRenderer = FindObjectOfType<PlayerRenderer>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.material.color;
        weaponDamage = GameObject.Find("Player").transform.Find("Weapon").GetComponentInChildren<WeaponDamage>();
    }

    private void OnEnable()
    {
        hp = maxhp;
    }

    private void Update()
    {
        HpCheck();
    }

    void HpCheck()
    {
        if (hp <= 0 && paze <= 1 && !iTime)
        {
            hp = 0;
            playerRenderer.sprite.color = playerHp.originalColor;
            playerHp.noDmgTime = false;
            playerHp.maxHp += upMax;
            playerHp.Hp += upMax+10;
            weaponDamage.Damage += upDamege;
            if (Clear != null)
            {
                Clear.SetActive(true);
                Time.timeScale = 0;
            }
            Destroy(gameObject);
        }
        else if (hp > maxhp)
        {
            hp = maxhp;
        }
        else if (hp <= 0 && paze > 1)
        {
            iTime = true;
            spriteRenderer.color = Color.black;
            hp = 1;
            maxhp = pazeHp[nowpaze - 1];
            if (hpRegenMotion)
            {
                StartCoroutine(HpRegenMotion());
            }
            else
            {
                hp = maxhp;
            }
            _paze--;
            nowpaze++;
        }
    }

    IEnumerator HpRegenMotion()
    {
        while (hp < maxhp)
        {
            hp += (int)(maxhp / 30);
            yield return new WaitForSeconds(0.1f);
        }
        hp = maxhp;
        iTime = false;
        spriteRenderer.color = Color.white;
    }
}
