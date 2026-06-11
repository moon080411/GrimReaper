using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    private AgentInput agentInput;
    [SerializeField] private GameObject player;
    public bool isCooltime = false;
    private bool attack = false;
    private float attackAngle = 135f;
    [SerializeField] private float swingSpeed = 500f;
    private float currentAngle = 0f;
    private float targetAngle = 0f;

    static int BulletMany = 1;

    BulletPoolPush stack;
    [SerializeField] private GameObject bulletPrefab;

    bool swinging = false;
    bool canChange = true;

    private AudioSource weaponSound;
    WeaponAttack weaponAttack;

    private void Awake()
    {
        agentInput = GetComponentInParent<AgentInput>();
        weaponAttack = GetComponentInChildren<WeaponAttack>();
        stack = GetComponentInParent<BulletPoolPush>();
        weaponSound = GetComponentInChildren<AudioSource>();
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        agentInput.Swinging += StartSwing;
        agentInput.NotSwing += StopSwing;
    }

    private void OnDisable()
    {
        agentInput.Swinging -= StartSwing;
        agentInput.NotSwing -= StopSwing;
    }

    private void Update()
    {
        Attacking();
    }

    private void Attacking()
    {
        if (attack && !isCooltime)
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        isCooltime = true;
        yield return StartCoroutine(SwingWeapon());
    }

    private IEnumerator SwingWeapon()
    {
        canChange = false;

        float startAngle = transform.localScale.x > 0 ? attackAngle : -attackAngle;
        float endAngle = transform.localScale.x > 0 ? -45 : 45;
        currentAngle = startAngle;
        targetAngle = endAngle;

        weaponSound?.Play();

        while (Mathf.Abs(currentAngle - targetAngle) > 0.1f)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, Time.deltaTime * swingSpeed);
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);
            yield return new WaitForSecondsRealtime(0.001f);

            if (Mathf.Abs(currentAngle) <= 45 / 2 && !swinging)
            {
                swinging = true;
                StartCoroutine(BulletSpawned());
            }
        }

        canChange = true;
        isCooltime = false;

        while (swinging)
        {
            yield return null;
        }
        weaponAttack.ha = true;

        if (!attack)
        {
            agentInput.followWeapon.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    private IEnumerator BulletSpawned()
    {
        stack.PushCheck();
        yield return new WaitForSeconds(0.1f);
        
        swinging = false;
    }

    private void StartSwing()
    {
        attack = true;
    }

    private void StopSwing()
    {
        attack = false;
    }

    public void WeaponDirection(Vector2 mousePos)
    {
        if (canChange)
        {
            transform.localScale = new Vector3(player.transform.position.x > mousePos.x ? -1 : 1, transform.localScale.y, transform.localScale.z);
        }
    }
}