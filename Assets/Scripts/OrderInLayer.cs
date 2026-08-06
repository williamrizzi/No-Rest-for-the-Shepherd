using UnityEngine;

public class OrderInLayer : MonoBehaviour
{
    public bool isStatic;
    public MeshRenderer render;

    public float point;

    private void Start()
    {
        render = GetComponent<MeshRenderer>();

        if (isStatic)
            Sort();
    }

    private void Update()
    {
        if (!isStatic)
            Sort();
    }

    private void Sort()
    {
        render.sortingOrder = Mathf.FloorToInt((transform.position.z - point) / 0.1f) * -1 + 100;
    }
}
