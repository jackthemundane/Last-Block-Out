using UnityEngine;
using System.Collections.Generic;

public class LaneLayout : MonoBehaviour
{
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private LevelBounds levelBounds;
    [SerializeField] private int spawnMarginCells = 3;

    public GridConfig GridConfig => gridConfig;
    public LevelBounds LevelBounds => levelBounds;
    public int SpawnMarginCells => spawnMarginCells;
    private readonly Dictionary<int, LaneRow> rowsByIndex = new Dictionary<int, LaneRow>();

    private void Awake()
    {
        foreach (LaneRow row in GetComponentsInChildren<LaneRow>())
        {
            int index = gridConfig.WorldToRow(row.transform.position.z);
            if (rowsByIndex.ContainsKey(index))
            {
                Debug.LogError($"{row.name} and {rowsByIndex[index].name} are both on row {index}.", row);
                continue;
            }

            rowsByIndex.Add(index, row);
        }
    }

    public bool TryGetRow(int index, out LaneRow row)
    {
        return rowsByIndex.TryGetValue(index, out row);
    }
}