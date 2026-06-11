using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class SwingAttack : MonoBehaviour
{
    private float swingSpeed = 500f;
    private GameObject swing1;
    private GameObject swing2;
    private GameObject player;

    Enemy enemy;

    private void Awake()
    {
        swing1 = transform.Find("Swing/Swing1").gameObject;
        swing2 = transform.Find("Swing/Swing2").gameObject;
        swing1.transform.Find("64_bonus_template").gameObject.transform.localScale = new Vector3(5, 5, 1);
        player = GameObject.Find("Player");
        swing1.SetActive(false);
        swing2.SetActive(false);
        enemy = GetComponentInParent<Enemy>();
    }

    private IEnumerator SwingCoroutine(GameObject swing, float initialAngle, bool reverse)
    {
        Vector3 initialScale = swing.transform.localScale;
        float direction = player.transform.position.x > swing.transform.position.x ? -1 : 1;
        swing.transform.localScale = new Vector3(0.1f * direction, 0.1f, initialScale.z);
        swing.SetActive(true);

        while (Mathf.Abs(swing.transform.localScale.x) < 1)
        {
            float newScaleX = Mathf.Min(1, Mathf.Abs(swing.transform.localScale.x) + 0.1f) * direction;
            float newScaleY = Mathf.Min(1, swing.transform.localScale.y + 0.1f);
            swing.transform.localScale = new Vector3(newScaleX, newScaleY, initialScale.z);
            yield return new WaitForSeconds(0.075f);
        }

        float currentAngle = 0f;
        float targetAngle = initialAngle * (reverse ? -1 : 1);

        while (Mathf.Abs(currentAngle - targetAngle) > 0.1f)
        {
            currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, Time.deltaTime * swingSpeed);
            swing.transform.rotation = Quaternion.Euler(0, 0, -currentAngle);
            yield return null;
        }

        swing.transform.rotation = Quaternion.Euler(0, 0, 0);
        swing.SetActive(false);
    }

    public IEnumerator SwingCombo()
    {
        if (enemy.nowpaze == 2)
        {
            swing1.transform.Find("64_bonus_template").gameObject.transform.localScale = new Vector3(11, 11, 1);
        }
        yield return StartCoroutine(SwingCoroutine(swing1, 200, false));
        yield return new WaitForSeconds(0.1f);
        if (enemy.nowpaze == 2)
        {
            yield return StartCoroutine(SwingCoroutine(swing2, 200, true));
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(SwingCoroutine(swing1, 200, false));
            StartCoroutine(SwingCoroutine(swing2, 200, true));
        }
    }
}
