using System.Collections.Generic;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    public List<GameObject> sheepList = new List<GameObject>();

    [Header("Distance between sheeps")]
    [Range(1f, 10f)]
    [SerializeField] private float baseDistance = 3f;

    [Range(0f, 2f)]
    [SerializeField] private float distanceIncrement = 0.6f;

    [Header("Noise")]
    [Range(0f, 1.5f)]
    [SerializeField] private float lateralSpread = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float sameSideChance = 0.4f; // chance de repetir o lado da ovelha anterior

    [Header("Player Trail")]
    [Range(0.05f, 0.5f)]
    [SerializeField] private float trailRecordInterval = 0.15f;

    private List<Vector3> trail = new List<Vector3>();
    private Dictionary<GameObject, float> lateralOffsets = new Dictionary<GameObject, float>();
    private float lastSide = 1f;

    void Start()
    {
        trail.Add(GetFlatPosition());
    }

    void FixedUpdate()
    {
        RecordTrail();
        TrimTrail();
    }

    private Vector3 GetFlatPosition()
    {
        Vector3 pos = transform.position;
        pos.y = 0f;
        return pos;
    }

    private void RecordTrail()
    {
        Vector3 currentPos = GetFlatPosition();

        if (trail.Count == 0 || Vector3.Distance(trail[0], currentPos) >= trailRecordInterval)
        {
            trail.Insert(0, currentPos);
        }
    }

    private void TrimTrail()
    {
        float maxNeeded = GetMaxDistanceNeeded() + 2f;
        float accumulated = 0f;

        for (int i = 1; i < trail.Count; i++)
        {
            accumulated += Vector3.Distance(trail[i - 1], trail[i]);
            if (accumulated > maxNeeded)
            {
                trail.RemoveRange(i + 1, trail.Count - (i + 1));
                break;
            }
        }
    }

    private float GetMaxDistanceNeeded()
    {
        if (sheepList.Count == 0) return baseDistance;
        return baseDistance + (sheepList.Count - 1) * distanceIncrement;
    }

    public void AddSheep(GameObject newSheep)
    {
        sheepList.Add(newSheep);
        AssignLateralOffset(newSheep);
    }

    public void RemoveSheep(GameObject sheep)
    {
        if (sheepList.Contains(sheep))
        {
            sheepList.Remove(sheep);
            lateralOffsets.Remove(sheep);
        }
    }

    //Random side of the sheep on the trail
    private void AssignLateralOffset(GameObject sheep)
    {        
        float side = (Random.value < sameSideChance) ? lastSide : -lastSide;
        lastSide = side;

        float amount = lateralSpread * Random.Range(0.5f, 1f);
        lateralOffsets[sheep] = side * amount;
    }

    public float GetDistance(GameObject sheep)
    {
        int index = sheepList.IndexOf(sheep);
        return baseDistance + index * distanceIncrement;
    }

    private Vector3 GetPointAtDistance(float distance, out Vector3 direction)
    {
        if (trail.Count == 0)
        {
            direction = Vector3.back;
            return GetFlatPosition();
        }

        float accumulated = 0f;

        for (int i = 0; i < trail.Count - 1; i++)
        {
            float segmentLength = Vector3.Distance(trail[i], trail[i + 1]);

            if (accumulated + segmentLength >= distance)
            {
                float remaining = distance - accumulated;
                float t = segmentLength > 0.0001f ? remaining / segmentLength : 0f;
                direction = (trail[i + 1] - trail[i]).normalized;
                return Vector3.Lerp(trail[i], trail[i + 1], t);
            }

            accumulated += segmentLength;
        }

        if (trail.Count >= 2)
        {
            Vector3 lastDir = (trail[trail.Count - 1] - trail[trail.Count - 2]).normalized;
            direction = lastDir;
            float extra = distance - accumulated;
            return trail[trail.Count - 1] + lastDir * extra;
        }

        direction = Vector3.back;
        return trail[trail.Count - 1];
    }

    public Vector3 GetTargetPosition(GameObject sheep, Transform player)
    {
        float dist = GetDistance(sheep);
        Vector3 pathPoint = GetPointAtDistance(dist, out Vector3 dir);

        Vector3 perpendicular = new Vector3(-dir.z, 0f, dir.x);
        float lateral = lateralOffsets.ContainsKey(sheep) ? lateralOffsets[sheep] : 0f;

        Vector3 targetPos = pathPoint + perpendicular * lateral;
        targetPos.y = 0f;
        return targetPos;
    }
}