using System.Threading;
using UnityEngine;

public class AnimController : MonoBehaviour
{
    public enum animState
    {
        idle, run, eating
    }

    public Sprite[] idle_Default;
    public Sprite[] run_Default;
    public Sprite[] eating_Default;

    public int spriteIndex;

    public animState state;

    public MeshRenderer render;
    public Material mat;

    public float animTimer;

    public float idleSpeed;
    public float runSpeed;
    public float eatingSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {       
        state = animState.idle;

        spriteIndex = 0;

        animTimer = 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (state == animState.idle) 
        {
            animTimer += Time.deltaTime * idleSpeed;

            if (animTimer > 1) 
            {
                ChangeFrame(idle_Default);                    
            }
        }
        else if (state == animState.run) 
        {
            animTimer += Time.deltaTime * runSpeed;

            if (animTimer > 1)
            {
                ChangeFrame(run_Default);
            }
        }
        else if (state == animState.eating)
        {
            animTimer += Time.deltaTime * eatingSpeed;

            if (animTimer > 1)
            {
                ChangeFrame(eating_Default);
            }
        }
    }

    private void ChangeFrame(Sprite[] sprite)
    {
        if (spriteIndex < sprite.Length)
        {
            mat.SetTexture("_BaseMap", sprite[spriteIndex].texture);
            spriteIndex++;
            animTimer = 0;
        }
        else
        {
            spriteIndex = 0;
            mat.SetTexture("_BaseMap", sprite[spriteIndex].texture);
            spriteIndex++;
            animTimer = 0;
        }
    }
}
