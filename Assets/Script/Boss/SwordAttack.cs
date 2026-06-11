using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    private float swingSpeed = 750f;
    private float currentAngle;
    private float targetAngle;
    GameObject child;
    Enemy enemy;

    private void Awake()
    {
        currentAngle = transform.rotation.eulerAngles.z;
        targetAngle = currentAngle + 360f;
        gameObject.SetActive(false);
        enemy = GetComponentInParent<Enemy>();
        child = transform.Find("64_bonus_template").gameObject;
    }

    private void OnEnable()
    {
        if (enemy.nowpaze == 2)
        {
            child.transform.localScale = new Vector3(3, 3, 1);
            child.transform.localPosition = new Vector3(1.3f, 1.3f, 1);
        }
    }

    public IEnumerator SwingWeapon()
    {
        yield return new WaitForSeconds(0.75f);
        while (true)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, Time.deltaTime * swingSpeed);
            transform.rotation = Quaternion.Euler(0, 0, currentAngle);

            if (Mathf.Abs(currentAngle - targetAngle) < 0.1f)
            {
                currentAngle = transform.rotation.eulerAngles.z;
                targetAngle = currentAngle + 360f;
                break;
            }

            yield return null;
        }
        End();
    }

    private void End()
    {
        gameObject.SetActive(false);
    }
}


