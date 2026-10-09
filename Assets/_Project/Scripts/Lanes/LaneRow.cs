using UnityEngine;

public enum RowType
{
    Safe,
    Traffic,
    Water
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
    [SerializeField] private LaneMover[] spawnPrefabs;

    private LaneLayout layout;
    private float spawnTimer;

    public int RowIndex => layout.GridConfig.WorldToRow(transform.position.z);
    public RowType Type => rowType;
    public Vector3 Velocity => (direction == LaneDirection.East ? Vector3.right : Vector3.left) * speed;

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
        if (rowType == RowType.Safe || spawnPrefabs.Length == 0)
        {
            return;
        }

        float distanceAlong = NextInterval() * speed;
        while (distanceAlong < TravelDistance())
        {
            Spawn(distanceAlong);
            distanceAlong += NextInterval() * speed;
        }
    }

    private void Update()
    {
        if (rowType == RowType.Safe || spawnPrefabs.Length == 0)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f)
        {
            return;
        }

        Spawn();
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

    private void Spawn(float distanceAlong = 0f)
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

        LaneMover prefab = spawnPrefabs[Random.Range(0, spawnPrefabs.Length)];
        LaneMover mover = Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
        mover.Launch(moveDirection, speed, TravelDistance() - distanceAlong);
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

        Gizmos.color = rowType switch
        {
            RowType.Traffic => new Color(1f, 0.3f, 0.3f, 0.35f),
            RowType.Water => new Color(0.3f, 0.5f, 1f, 0.35f),
            _ => new Color(0.3f, 1f, 0.3f, 0.25f),
        };

        Vector3 size = max - min;
        size.y = 0.1f;
        Gizmos.DrawCube((min + max) * 0.5f, size);
    }
}