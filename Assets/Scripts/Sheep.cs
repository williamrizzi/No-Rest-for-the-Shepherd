using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class Sheep : MonoBehaviour
{
    private FlockManager flockManager;

    [SerializeField] private bool canEat;
    private float eatTimer;
    [SerializeField] private float eatCooldown;

    private bool canFollow;
    private GameObject target;
    public float moveSpeed;
    private float distance;
    private Rigidbody rb;

    private float distanceToPlayer;

    private Animator anim;
    private SheepAnim sheepAnim;

    public int life;

    private CapsuleCollider capsuleCol;
     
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

        anim = GetComponentInChildren<Animator>();
        sheepAnim = GetComponentInChildren<SheepAnim>();

        distanceToPlayer = flockManager.GetDistance(gameObject);
    }

    void FixedUpdate()
    {
        //Calculate the distance between Me and Player
        distance = Vector3.Distance(transform.position, target.transform.position);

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

        if(life <= 0)
        {
            KillMe();
        }
    }

    private void Follow()
    {
        if (target == null) return;
                
        if (distance > flockManager.GetDistance(gameObject))
        {
            transform.position = Vector3.Lerp(transform.position, target.transform.position, moveSpeed * Time.deltaTime);
        }

        //Set Animation Run
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }

        //Set Direction of Sprite
        if (target.transform.position.x < transform.position.x)
        {
            sheepAnim.rotDir = true;
        }
        else
        {
            sheepAnim.rotDir = false;
        }        
    }

    public void KillMe()
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<FlockManager>().RemoveSheep(this.gameObject);
        Destroy(gameObject);
    }

    //Make Collisions
    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == "Player" && canEat)
        {
            canEat = false;

            GetComponent<BoxCollider>().enabled = false;

            other.GetComponent<FlockManager>().AddSheep(this.gameObject);

            StartCoroutine(ActiveCollider());

            canFollow = true;
        }
    }
}
