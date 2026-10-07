using System;
using UnityEngine;

public class PlayerHitDetector : MonoBehaviour
{
    public event Action<Hazard> OnHitByHazard;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Hazard hazard))
        {
            return;
        }

        OnHitByHazard?.Invoke(hazard);
    }
}