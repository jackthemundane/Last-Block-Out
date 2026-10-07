using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Vector2Int startCell;
    [SerializeField] private LevelBounds levelBounds;

    private IPlayerInput input;
    private Vector2Int currentCell;

    public Vector2Int CurrentCell => currentCell;

    private void Awake()
    {
        input = new DefaultPlayerInput();
    }

    private void Start()
    {
        PlaceAt(startCell);
    }

    private void Update()
    {
        if (gameManager.Phase != GamePhase.Playing)
        {
            return;
        }

        Vector2Int direction = input.GetMoveDirectionPressed();
        if (direction == Vector2Int.zero)
        {
            return;
        }

        Vector2Int nextCell = currentCell + direction;
        if (!levelBounds.Contains(nextCell))
        {
            return;
        }

        PlaceAt(nextCell);
    }

    private void PlaceAt(Vector2Int cell)
    {
        currentCell = cell;
        transform.position = gridConfig.CellToWorld(cell);
    }
}