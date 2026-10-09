using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LevelBounds levelBounds;
    [SerializeField] private Transform visual;
    [SerializeField] private Vector2Int startCell;
    [SerializeField] private float moveDuration = 0.18f;

    private IPlayerInput input;
    private Vector2Int currentCell;
    private bool isMoving;
    private float moveTimer;
    private Vector3 moveFrom;
    private Vector3 moveTo;
    private Vector2Int bufferedDirection;

    public Vector2Int CurrentCell => currentCell;
    public bool IsMoving => isMoving;

    public event Action OnMoveStarted;
    public event Action OnMoveFinished;

    private void Awake()
    {
        input = new DefaultPlayerInput();
    }

    private void Start()
    {
        PlaceAt(startCell);
    }

    public void Respawn()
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
        if (direction != Vector2Int.zero)
        {
            bufferedDirection = direction;
        }

        if (isMoving)
        {
            UpdateMove();
        }

        if (!isMoving && bufferedDirection != Vector2Int.zero)
        {
            Vector2Int next = bufferedDirection;
            bufferedDirection = Vector2Int.zero;
            TryStartMove(next);
        }
    }

    private void TryStartMove(Vector2Int direction)
    {
        Vector2Int nextCell = currentCell + direction;
        if (!levelBounds.Contains(nextCell))
        {
            return;
        }

        visual.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));

        moveFrom = transform.position;
        moveTo = gridConfig.CellToWorld(nextCell);
        moveTimer = 0f;
        isMoving = true;
        currentCell = nextCell;
        OnMoveStarted?.Invoke();
    }

    private void UpdateMove()
    {
        moveTimer += Time.deltaTime;
        float t = Mathf.Clamp01(moveTimer / moveDuration);
        float eased = 1f - (1f - t) * (1f - t);

        transform.position = Vector3.Lerp(moveFrom, moveTo, eased);

        if (t >= 1f)
        {
            isMoving = false;
            OnMoveFinished?.Invoke();
        }
    }

    private void PlaceAt(Vector2Int cell)
    {
        if (isMoving)
        {
            isMoving = false;
            OnMoveFinished?.Invoke();
        }
        bufferedDirection = Vector2Int.zero;
        currentCell = cell;
        transform.position = gridConfig.CellToWorld(cell);
    }
}