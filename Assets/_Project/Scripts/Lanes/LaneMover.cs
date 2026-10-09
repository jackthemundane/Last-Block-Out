using UnityEngine;

public class LaneMover : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float travelDistance = 100f;

    private Vector3 direction = Vector3.right;
    private float travelled;

    public Vector3 Velocity => direction * speed;

    public void Launch(Vector3 moveDirection, float moveSpeed, float distance)
    {
        direction = moveDirection.normalized;
        speed = moveSpeed;
        travelDistance = distance;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position += direction * step;
        travelled += step;

        if (travelled >= travelDistance)
        {
            Destroy(gameObject);
        }
    }
}
