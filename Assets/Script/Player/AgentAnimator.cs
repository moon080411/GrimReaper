using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgentAnimator : MonoBehaviour
{
    public Animator animator;
    private AgentInput agentInput;
    private PlayerMovement pm;
    private PlayerFly pf;

    void Start()
    {
        agentInput = GetComponentInParent<AgentInput>();
        animator = GetComponent<Animator>();
        pm = GetComponentInParent<PlayerMovement>();
        pf = GetComponentInParent<PlayerFly>();
    }

    void Update()
    {
        CheckGroundAnim();
        animator.SetBool("Is_Walking", Mathf.Abs(pm.rd.velocity.x) > 0.02f);
    }

    public void JumpAnim()
    {
        animator.SetBool("Is_Jumping", true);
    }

    public void CheckGroundAnim()
    {
        Debug.DrawRay(pm.rd.position, Vector3.down * 0.63f, new Color(0, 1, 0));

        RaycastHit2D raycastHit2D = Physics2D.Raycast(pm.rd.position, Vector3.down, 0.63f, LayerMask.GetMask("Platform"));

        if (raycastHit2D.collider != null && raycastHit2D.distance < 0.63f)
        {
            animator.SetBool("Is_Jumping", false);
            pf.GroudDown();
        }
        else
        {
            animator.SetBool("Is_Jumping", true);
        }
    }
}
