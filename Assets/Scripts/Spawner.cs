using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject sheep;

    public float offSetX;

    [Header("Variação de tamanho")]
    [Range(0.5f, 1f)]
    [SerializeField] private float minScale = 0.9f;

    [Range(1f, 1.5f)]
    [SerializeField] private float maxScale = 1.1f;

    void Start()
    {
        int rand = Random.Range(1, 21);
        if (rand <= 10)
        {
            Vector3 pos = new Vector3(transform.position.x - offSetX, 0, transform.position.z);
            GameObject obj = Instantiate(sheep, pos, Quaternion.identity);
            ApplyRandomScale(obj);
        }
        else
        {
            Vector3 pos = new Vector3(transform.position.x + offSetX, 0, transform.position.z);
            GameObject obj = Instantiate(sheep, pos, Quaternion.identity);
            obj.GetComponentInChildren<SheepAnim>().rotDir = true;
            ApplyRandomScale(obj);
        }
    }

    private void ApplyRandomScale(GameObject obj)
    {
        float scale = Random.Range(minScale, maxScale);
        obj.transform.localScale = Vector3.one * scale;
    }
}
