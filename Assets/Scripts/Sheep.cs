using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class Sheep : MonoBehaviour
{
    [Header("Script References")]
    private FlockManager flockManager;
    private SheepAnim sheepAnim;

    [Header("Component References")]
    private Rigidbody rb;
    private Animator anim;

    [Header("Follow")]
    [SerializeField] private float startMoveDistance = 0.6f;
    [SerializeField] private float stopMoveDistance = 0.15f;

    private bool canFollow;
    private GameObject target;

    private bool isMoving = false;

    [Header("Aceleração")]
    [Range(1f, 10f)]
    [SerializeField] private float moveSpeed = 4.5f;

    private float currentSpeed = 0f;

    [Range(0.05f, 1f)]
    [SerializeField] private float accelerationTime = 0.15f;    

    [Range(0.01f, 1f)]
    [SerializeField] private float decelerationTime = 0.05f;

    [Header("Virada de sprite")]
    [Range(0.001f, 0.5f)]
    [SerializeField] private float flipDeadzone = 0.05f;

    [Header("Collisions")]
    private CapsuleCollider capsuleCol;

    [Header("Animations")]
    public float animMultiplier;

    private bool canEat;
    private float eatTimer;
    [SerializeField] private float eatCooldown;

    [Header("Stats")]
    public int life;

    //Eat Anim Cycle
    IEnumerator EatGrass()
    {
        anim.SetBool("Eat", true);
        yield return new WaitForSeconds(0.2f);
        anim.SetBool("Eat", false);
    }

    IEnumerator ActiveCollider()
    {
        yield return new WaitForSeconds(1f);
        capsuleCol.enabled = true;
    }

    void Start()
    {
        flockManager = GameObject.FindGameObjectWithTag("Player").GetComponent<FlockManager>();
        capsuleCol = GetComponent<CapsuleCollider>();

        canEat = true;
        eatTimer = eatCooldown * 0.85f;

        canFollow = false;

        target = GameObject.FindGameObjectWithTag("Player");

        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        anim = GetComponentInChildren<Animator>();
        sheepAnim = GetComponentInChildren<SheepAnim>();

        animMultiplier = Random.Range(0.75f, 1.32f);
        anim.SetFloat("SpeedMultiplier", animMultiplier);
    }

    void FixedUpdate()
    {
        //Verify eat anim on stand by
        if (canEat)
        {
            eatTimer += Time.deltaTime;
            if (eatTimer > eatCooldown)
            {
                StartCoroutine(EatGrass());
                eatTimer = 0;
            }
        }
        else if (canFollow) //Follow Player
        {
            Follow();
        }

        if (life <= 0)
        {
            KillMe();
        }
    }

    private void Follow()
    {
        if (target == null) return;

        Vector3 targetPos = flockManager.GetTargetPosition(gameObject, target.transform);
        Vector3 currentPos = transform.position;
        currentPos.y = 0f;

        Vector3 toTarget = targetPos - currentPos;
        float distanceToTarget = toTarget.magnitude;

        if (!isMoving && distanceToTarget > startMoveDistance)
        {
            isMoving = true;
        }
        else if (isMoving && distanceToTarget <= stopMoveDistance)
        {
            isMoving = false;
        }

        // Aceleração/Desaceleração
        float targetSpeed = isMoving ? moveSpeed : 0f;
        float rate = isMoving
            ? moveSpeed / Mathf.Max(accelerationTime, 0.0001f)
            : moveSpeed / Mathf.Max(decelerationTime, 0.0001f);

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);
                
        if (Mathf.Abs(toTarget.x) > flipDeadzone)
        {
            sheepAnim.rotDir = toTarget.x < 0f;
        }
        
        if (currentSpeed > 0.01f)
        {
            Vector3 newPos = Vector3.MoveTowards(currentPos, targetPos, currentSpeed * Time.fixedDeltaTime);
            newPos.y = 0f;
            rb.MovePosition(newPos);
        }

        anim.SetBool("Run", currentSpeed > 0.01f);
    }

    public void KillMe()
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<FlockManager>().RemoveSheep(this.gameObject);
        Destroy(gameObject);
    }

    //Make Collisions
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player" && canEat)
        {
            canEat = false;

            GetComponent<BoxCollider>().enabled = false;

            other.GetComponent<FlockManager>().AddSheep(this.gameObject);

            StartCoroutine(ActiveCollider());

            canFollow = true;
        }
    }
}