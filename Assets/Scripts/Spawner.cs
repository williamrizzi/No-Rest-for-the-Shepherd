using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject sheep;

    public float offSetX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int rand = Random.Range(1, 21);
        if(rand <= 10)
        {
            Vector3 pos = new Vector3(transform.position.x - offSetX, 0, transform.position.z);
            Instantiate(sheep, pos, Quaternion.identity);
        }
        else
        {
            Vector3 pos = new Vector3(transform.position.x + offSetX, 0, transform.position.z);
            GameObject obj = Instantiate(sheep, pos, Quaternion.identity);
            obj.GetComponentInChildren<SheepAnim>().rotDir = true;
        }            
    }
}
