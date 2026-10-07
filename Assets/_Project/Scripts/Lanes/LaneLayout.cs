using UnityEngine;

public class LaneLayout : MonoBehaviour
{
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private LevelBounds levelBounds;
    [SerializeField] private int spawnMarginCells = 3;

    public GridConfig GridConfig => gridConfig;
    public LevelBounds LevelBounds => levelBounds;
    public int SpawnMarginCells => spawnMarginCells;
}