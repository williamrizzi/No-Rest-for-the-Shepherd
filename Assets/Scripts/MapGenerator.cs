using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public int mapSize;
    public int mapDistance;

    public float posStart;
    public float posActual;

    public GameObject[] chunkStart;
    public GameObject[] chunkMiddle;
    public GameObject[] chunkEnd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void GenerateMap()
    {
        for(int i = 1; i <= mapSize; i++)
        {            
            if(i == 1)
            {
                Vector3 temp = new Vector3(posStart, 0, 0);
                Instantiate(chunkStart[0], temp, Quaternion.identity);                
            }
            else if( i == mapSize)
            {
                Vector3 temp = new Vector3(posActual, 0, 0);
                Instantiate(chunkEnd[0], temp, Quaternion.identity);
            }
            else
            {
                Vector3 temp = new Vector3(posActual, 0, 0);
                Instantiate(chunkMiddle[0], temp, Quaternion.identity);     
            }

            posActual += mapDistance;
        }
    }
}
