using System;
using UnityEngine;

public class PlayerHitDetector : MonoBehaviour
{
    [SerializeField] private BoxCollider body;
    [SerializeField] private LayerMask platformMask;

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
        Bounds bounds = body.bounds;
        return Physics.CheckBox(bounds.center, bounds.extents, Quaternion.identity, platformMask, QueryTriggerInteraction.Collide);
    }
}