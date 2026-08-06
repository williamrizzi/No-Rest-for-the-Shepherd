using System;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UIElements;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class SheepAnim : MonoBehaviour
{
    public enum skinState
    {
        sheep
    }

    public skinState skin;

    public Sprite[] idle_Default_Left;
    public Sprite[] idle_Default_Right;
    public Sprite[] run_Default_Left;
    public Sprite[] run_Default_Right;
    public Sprite[] eating_Default_Left;
    public Sprite[] eating_Default_Right;

    private Sprite[] actualSprites;

    private Material mat;

    public bool rotDir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skin = skinState.sheep;

        mat = GetComponent<MeshRenderer>().material;

        if (rotDir == false)
        {
            actualSprites = idle_Default_Right;
        }
        else
        {
            actualSprites = idle_Default_Left;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeFrame(string animation)
    {
        string[] temp = animation.Split(',');

        GetSkin(temp[0]);

        if (mat != null) 
        {
            int frame = Convert.ToInt32(temp[1]);
            mat.SetTexture("_BaseMap", actualSprites[frame].texture);
        }        
    }    

    private void GetSkin(string anim)
    {
        if(anim == "idle")
        {
            if (skin == skinState.sheep) 
            {   
                if(rotDir == false)
                {
                    actualSprites = idle_Default_Right;
                }
                else
                {
                    actualSprites = idle_Default_Left;
                }
            }
        }
        else if (anim == "run") 
        {
            if (skin == skinState.sheep)
            {
                if (rotDir == false)
                {
                    actualSprites = run_Default_Right;
                }
                else
                {
                    actualSprites = run_Default_Left;
                }
            }
        }
        else if(anim == "eat")
        {
            if (skin == skinState.sheep)
            {
                if (rotDir == false)
                {
                    actualSprites = eating_Default_Right;
                }
                else
                {
                    actualSprites = eating_Default_Left;
                }
            }
        }
        
    }
}
