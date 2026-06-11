using System.Collections;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SwordSpawned : MonoBehaviour
{
    private GameObject[] swords;
    private float[] swordRotations;
    private SwordMove[] swordMoves;
    private int stepInterval = 3;

    private Coroutine coroutine;

    private bool ha= true;

    Enemy enemy;

    [SerializeField] TextMeshProUGUI text;
    
    PlayerHp playerHp;

    BossAttack bossAttack;

    public int time;

    private void Awake()
    {
        playerHp = FindAnyObjectByType<PlayerHp>();
        swords = new GameObject[12];
        bossAttack = GetComponentInParent<BossAttack>();
        swordRotations = new float[12];
        swordMoves = new SwordMove[12];
        enemy = GetComponentInParent<Enemy>();
        for (int i = 0; i < swords.Length; i++)
        {
            swords[i] = transform.Find((i + 1).ToString())?.gameObject;
            if (swords[i] != null)
            {
                swordRotations[i] = swords[i].transform.rotation.eulerAngles.z;
                swords[i].transform.rotation = Quaternion.Euler(0, 0, 0);
                swordMoves[i] = swords[i].GetComponentInChildren<SwordMove>();
                swords[i].SetActive(false);
            }
        }
    }
    private void OnEnable()
    {
    }
    private void Update()
    {
        if (enemy.nowpaze == 2)
        {
            stepInterval = 1;
        }
        if (SwordMove.count == 0)
        {
            time = 0;
            StopCoroutine(coroutine);
            coroutine = null;
            text.text = " ";
        }
        if (time >= 7)
        {
            time = 0;
            playerHp.Hp = 0;
            text.text = "no attack";
        }
        if (enemy.nowpaze == 2)
        {
            stepInterval = 1;
        }
    }
    public IEnumerator SpawnSwords()
    {
        for (int i = 0; i < swords.Length; i += stepInterval)
        {
            swords[i]?.SetActive(true);
        }

        yield return StartCoroutine(PositionSwords());
    }
    public IEnumerator timeCheack()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            if (!bossAttack.attacked)
            {
                time += 1;
            }
            text.text = (7 - time).ToString();
        }
    }
    private IEnumerator PositionSwords()
    {
        bool allSwordsInPlace = false;
        while (!allSwordsInPlace)
        {
            allSwordsInPlace = true;

            for (int i = 0; i < swords.Length; i += stepInterval)
            {
                if (swords[i] != null)
                {
                    float currentZAngle = swords[i].transform.rotation.eulerAngles.z;
                    float targetZAngle = swordRotations[i];

                    if (Mathf.Abs(Mathf.DeltaAngle(currentZAngle, targetZAngle)) > 0f)
                    {
                        allSwordsInPlace = false;
                        float newAngle = Mathf.MoveTowardsAngle(currentZAngle, targetZAngle, Time.deltaTime * 100);
                        swords[i].transform.rotation = Quaternion.Euler(0, 0, newAngle);
                    }
                }
            }

            yield return null;
        }

        for (int i = 0; i < swords.Length; i += stepInterval)
        {
            if (swordMoves[i] != null)
            {
                swordMoves[i].StartMoving();
            }
        }
        if (coroutine == null)
        {
            coroutine = StartCoroutine(timeCheack());
        }
    }
}