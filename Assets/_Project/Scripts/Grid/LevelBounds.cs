using UnityEngine;

public class LevelBounds : MonoBehaviour
{
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private Vector2Int minCell;
    [SerializeField] private Vector2Int maxCell;

    public Vector2Int MinCell => minCell;
    public Vector2Int MaxCell => maxCell;

    public Vector3 WorldMin => gridConfig.CellCornerToWorld(minCell);
    public Vector3 WorldMax => gridConfig.CellCornerToWorld(maxCell + Vector2Int.one);

    public bool Contains(Vector2Int cell)
    {
        return cell.x >= minCell.x && cell.x <= maxCell.x
            && cell.y >= minCell.y && cell.y <= maxCell.y;


    }

    private void OnDrawGizmos()
    {
        if (gridConfig == null)
        {
            return;
        }

        Vector3 min = WorldMin;
        Vector3 max = WorldMax;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((min + max) * 0.5f, max - min);
    }
}