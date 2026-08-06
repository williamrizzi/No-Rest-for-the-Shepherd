using UnityEngine;

public class CameraSmooth : MonoBehaviour
{
    public float speed;
    public GameObject player;
    private Vector3 pos;

    // Update is called once per frame
    void LateUpdate()
    {
        if (player != null) 
        { 
            if(player.transform.position.x > transform.position.x)
            {
                pos = new Vector3(player.transform.position.x, 7f, -9.4f);
                transform.position = Vector3.Lerp(transform.position, pos, speed * Time.deltaTime);
            }
        }
    }
}
