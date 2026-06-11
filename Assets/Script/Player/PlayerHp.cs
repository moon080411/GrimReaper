using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHp : MonoBehaviour
{
    public float Hp { get; set; }
    public float maxHp;
    public bool noDmgTime = false;
    
    PlayerRenderer playerRenderer;
    [SerializeField] public float iTime { get; set; }
    public Color originalColor;
    public float flashDuration = 0.25f;

    private void Start()
    {
        maxHp = 100;
        playerRenderer = FindObjectOfType<PlayerRenderer>();
        Hp = maxHp;
        iTime = 0.5f;
        originalColor = playerRenderer.sprite.color;
        Time.timeScale = 1;
    }

    private void Update()
    {
        if (Hp <= 0)
        {
            Hp = 0;
            Setting.Instance.Die();
        }
        if (Hp > maxHp)
        {
            Hp = maxHp;
        }
    }

    public void OnAttacked()
    {
        TakeDamage();
    }

    public void TakeDamage()
    {
        StartCoroutine(FlashWhite());
    }

    private IEnumerator FlashWhite()
    {
        playerRenderer.sprite.color = Color.red;
        yield return new WaitForSeconds(iTime);
        noDmgTime = false;
        playerRenderer.sprite.color = originalColor;
    }
}
