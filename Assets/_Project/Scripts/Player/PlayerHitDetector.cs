using System;
using UnityEngine;

public class PlayerHitDetector : MonoBehaviour
{
    [SerializeField] private BoxCollider body;
    [SerializeField] private LayerMask platformMask;

    private readonly Collider[] overlapBuffer = new Collider[4];

    public event Action<Hazard> OnHitByHazard;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Hazard hazard))
        {
            return;
        }

        OnHitByHazard?.Invoke(hazard);
    }

    public bool IsOnPlatform()
    {
        return TryGetPlatform(out _);
    }

    public bool TryGetPlatform(out LaneMover platform)
    {
        return TryGetPlatformAt(transform.position, out platform);
    }

    public bool TryGetPlatformAt(Vector3 point, out LaneMover platform)
    {
        Bounds bounds = body.bounds;
        Vector3 centre = point + (bounds.center - transform.position);
        int count = Physics.OverlapBoxNonAlloc(centre, bounds.extents, overlapBuffer, Quaternion.identity, platformMask, QueryTriggerInteraction.Collide);

        platform = null;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            if (!overlapBuffer[i].TryGetComponent(out LaneMover candidate))
            {
                continue;
            }

            float distance = Mathf.Abs(candidate.transform.position.x - point.x);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                platform = candidate;
            }
        }

        return platform != null;
    }
}