using UnityEngine;

public enum RowType
{
    Safe,
    Traffic
}

public enum LaneDirection
{
    East,
    West
}

public class LaneRow : MonoBehaviour
{
    [SerializeField] private RowType rowType = RowType.Safe;
    [SerializeField] private LaneDirection direction = LaneDirection.East;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float minSpawnInterval = 1.5f;
    [SerializeField] private float maxSpawnInterval = 3f;
    [SerializeField] private Hazard[] hazardPrefabs;

    private LaneLayout layout;
    private float spawnTimer;

    public int RowIndex => layout.GridConfig.WorldToRow(transform.position.z);

    private void Awake()
    {
        layout = GetComponentInParent<LaneLayout>();
    }

    private void Start()
    {
        Prewarm();
        spawnTimer = NextInterval();
    }

    private void Prewarm()
    {
        if (rowType != RowType.Traffic || hazardPrefabs.Length == 0)
        {
            return;
        }

        float distanceAlong = NextInterval() * speed;
        while (distanceAlong < TravelDistance())
        {
            SpawnHazard(distanceAlong);
            distanceAlong += NextInterval() * speed;
        }
    }

    private void Update()
    {
        if (rowType != RowType.Traffic || hazardPrefabs.Length == 0)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f)
        {
            return;
        }

        SpawnHazard();
        spawnTimer = NextInterval();
    }

    private float NextInterval()
    {
        return Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private float TravelDistance()
    {
        LevelBounds bounds = layout.LevelBounds;
        int margin = layout.SpawnMarginCells;
        int columnsToTravel = bounds.MaxCell.x - bounds.MinCell.x + 2 * margin;
        return columnsToTravel * layout.GridConfig.CellSize;
    }

    private void SpawnHazard(float distanceAlong = 0f)
    {
        GridConfig grid = layout.GridConfig;
        LevelBounds bounds = layout.LevelBounds;
        int margin = layout.SpawnMarginCells;

        int startColumn = direction == LaneDirection.East
            ? bounds.MinCell.x - margin
            : bounds.MaxCell.x + margin;

        Vector3 moveDirection = direction == LaneDirection.East ? Vector3.right : Vector3.left;
        Vector3 spawnPosition = grid.CellToWorld(new Vector2Int(startColumn, RowIndex))
            + moveDirection * distanceAlong;

        Hazard prefab = hazardPrefabs[Random.Range(0, hazardPrefabs.Length)];
        Hazard hazard = Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
        hazard.Launch(moveDirection, speed, TravelDistance() - distanceAlong);
    }

    private void OnValidate()
    {
        if (maxSpawnInterval < minSpawnInterval)
        {
            maxSpawnInterval = minSpawnInterval;
        }
    }

    private void OnDrawGizmos()
    {
        LaneLayout gizmoLayout = GetComponentInParent<LaneLayout>();
        if (gizmoLayout == null || gizmoLayout.GridConfig == null || gizmoLayout.LevelBounds == null)
        {
            return;
        }

        GridConfig grid = gizmoLayout.GridConfig;
        int row = grid.WorldToRow(transform.position.z);
        Vector3 min = grid.CellCornerToWorld(new Vector2Int(gizmoLayout.LevelBounds.MinCell.x, row));
        Vector3 max = grid.CellCornerToWorld(new Vector2Int(gizmoLayout.LevelBounds.MaxCell.x + 1, row + 1));

        Gizmos.color = rowType == RowType.Traffic
            ? new Color(1f, 0.3f, 0.3f, 0.35f)
            : new Color(0.3f, 1f, 0.3f, 0.25f);

        Vector3 size = max - min;
        size.y = 0.1f;
        Gizmos.DrawCube((min + max) * 0.5f, size);
    }
}