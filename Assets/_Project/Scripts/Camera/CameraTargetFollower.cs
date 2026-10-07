using UnityEngine;

public class CameraTargetFollower : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private LevelBounds levelBounds;
    [SerializeField] private float marginX = 25f;
    [SerializeField] private float marginBottom = 14f;
    [SerializeField] private float marginTop = 18f;

    private void LateUpdate()
    {
        Vector3 min = levelBounds.WorldMin;
        Vector3 max = levelBounds.WorldMax;

        float x = ClampOrCentre(player.position.x, min.x + marginX, max.x - marginX);
        float z = ClampOrCentre(player.position.z, min.z + marginBottom, max.z - marginTop);

        transform.position = new Vector3(x, 0f, z);
    }

    private static float ClampOrCentre(float value, float low, float high)
    {
        if (low > high)
        {
            return (low + high) * 0.5f;
        }

        return Mathf.Clamp(value, low, high);
    }
}