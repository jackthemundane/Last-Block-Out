using UnityEngine;

[CreateAssetMenu(fileName = "GridConfig", menuName = "Last Block Out/Grid Config")]
public class GridConfig : ScriptableObject
{
    [SerializeField] private float cellSize = 5f;

    public float CellSize => cellSize;

    public Vector3 CellToWorld(Vector2Int cell)
    {
        float half = cellSize * 0.5f;
        return CellCornerToWorld(cell) + new Vector3(half, 0f, half);
    }

    public Vector3 CellCornerToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x * cellSize, 0f, cell.y * cellSize);
    }

    public int WorldToRow(float worldZ)
    {
        return Mathf.RoundToInt(worldZ / cellSize);
    }

    public int WorldToColumn(float worldX)
    {
        return Mathf.FloorToInt(worldX / cellSize);
    }
}