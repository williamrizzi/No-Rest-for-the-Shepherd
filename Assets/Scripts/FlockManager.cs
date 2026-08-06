using System.Collections.Generic;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    public List<GameObject> sheepList = new List<GameObject>();

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void AddSheep(GameObject newSheep)
    {
        sheepList.Add(newSheep);
    }
    public void RemoveSheep(GameObject sheep)
    {
        if (sheepList.Contains(sheep))
        {
            sheepList.Remove(sheep);
        }
    }

    //Calculate distance and index of new sheeps on list
    public float GetDistance(GameObject sheep)
    {
        int index = sheepList.IndexOf(sheep);
        return 3f + index * .4f;
    }
}
