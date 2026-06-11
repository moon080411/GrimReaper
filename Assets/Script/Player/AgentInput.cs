using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;

public class AgentInput : MonoBehaviour
{
    private Camera mainCam;
    public Vector3 moveDir { get; private set; }
    public UnityEvent<Vector2> OnPointerChange;
    public event Action Swinging;
    public event Action NotSwing;
    public event Action OnSpecialAttack1;
    [SerializeField] GameObject weapon;
    public GameObject followWeapon;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        GetMousePos();
        MoveInput();
        ClickCheck();
        Sp1();
    }

    private void GetMousePos()
    {
        Vector2 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        OnPointerChange?.Invoke(mousePos);
    }

    private void ClickCheck()
    {
        if (Input.GetMouseButtonDown(0))
        {
            followWeapon.SetActive(false);
            weapon.SetActive(true);
            Swinging?.Invoke();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            NotSwing?.Invoke();
        }
    }

    private void MoveInput()
    {
        float x = Input.GetAxis("Horizontal");
        moveDir = new Vector3(x, 0, 0);
    }

    private void Sp1()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnSpecialAttack1?.Invoke();
        }
    }
}

