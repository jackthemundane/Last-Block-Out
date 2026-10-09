using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LevelBounds levelBounds;
    [SerializeField] private LaneLayout laneLayout;
    [SerializeField] private Transform visual;
    [SerializeField] private Vector2Int startCell;
    [SerializeField] private float moveDuration = 0.18f;
    [SerializeField] private PlayerHitDetector hitDetector;

    private IPlayerInput input;
    private Vector2Int currentCell;
    private bool isMoving;
    private float moveTimer;
    private Vector3 moveFrom;
    private Vector3 moveTo;
    private LaneMover landingPlatform;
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

        if (!isMoving)
        {
            RidePlatform();
        }
    }

    private void RidePlatform()
    {
        if (!hitDetector.TryGetPlatform(out LaneMover platform))
        {
            return;
        }

        transform.position += platform.Velocity * Time.deltaTime;
        currentCell.x = gridConfig.WorldToColumn(transform.position.x);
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
        Vector3 searchPoint = moveTo;

        if (laneLayout.TryGetRow(nextCell.y, out LaneRow row))
        {
            searchPoint -= row.Velocity * moveDuration;
        }

        hitDetector.TryGetPlatformAt(searchPoint, out landingPlatform);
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

        if (landingPlatform != null)
        {
            moveTo.x = landingPlatform.transform.position.x;
        }

        transform.position = Vector3.Lerp(moveFrom, moveTo, eased);

        if (t >= 1f)
        {
            isMoving = false;
            currentCell.x = gridConfig.WorldToColumn(transform.position.x);
            landingPlatform = null;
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
        landingPlatform = null;
        currentCell = cell;
        transform.position = gridConfig.CellToWorld(cell);
    }
}