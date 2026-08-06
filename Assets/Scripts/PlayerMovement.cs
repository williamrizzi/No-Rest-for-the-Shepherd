using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    private Vector3 moveInput;

    private bool lastDir;

    private AnimController animCtrl;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        animCtrl = GetComponentInChildren<AnimController>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(moveX, 0, moveY).normalized;

        SetAnimation();

        SpriteDirection(moveX);

        //Set Movement
        rb.linearVelocity = moveInput * moveSpeed;
    }

    //Set direction of sprite
    private void SpriteDirection(float horizontal)
    {
        if (horizontal < 0f)
        {
            //GetComponentInChildren<SpriteRenderer>().flipX = true;
            lastDir = true;
        }
        else if (horizontal > 0f)
        {
            //GetComponentInChildren<SpriteRenderer>().flipX = false;
            lastDir = false;
        }
        else
        {
            //GetComponentInChildren<SpriteRenderer>().flipX = lastDir;
        }
    }

    //Set Run Animation
    private void SetAnimation()
    {
        if (rb.linearVelocity.magnitude > 0.01f)
        {
            animCtrl.state = AnimController.animState.run;
        }
        else
        {
            animCtrl.state = AnimController.animState.idle;
        }
    }
}
