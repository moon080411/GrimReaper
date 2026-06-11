using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    [SerializeField]GameObject boss;
    [SerializeField]GameObject door;
    [SerializeField] GameObject bossHpBar;
    [SerializeField] GameObject bossHpText;
    [SerializeField] GameObject bossNameText;
    [SerializeField] GameObject bossSound;
    [SerializeField] GameObject enemySound;
    [SerializeField] GameObject dis;
    private void Start()
    {
        boss.SetActive(false);
        door.SetActive(false);
        bossHpBar.SetActive(false);
        bossHpText.SetActive(false);
        bossNameText.SetActive(false);
        bossSound.SetActive(false);
        enemySound.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemySound.SetActive(false);
            bossSound.SetActive(true);
            bossNameText.SetActive(true);
            boss.SetActive(true);
            door.SetActive(true);
            bossHpBar.SetActive(true);
            bossHpText.SetActive(true);
            transform.position = new Vector3(0,50,0);
            Destroy(dis);
        }
    }
}
