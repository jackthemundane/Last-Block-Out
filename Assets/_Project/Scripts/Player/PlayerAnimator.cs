using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int SprintSpeedHash = Animator.StringToHash("SprintSpeed");

    [SerializeField] private PlayerMovement movement;
    [SerializeField] private Transform visual;
    [SerializeField] private float stopGraceTime = 0.12f;
    [SerializeField] private float sprintSpeed = 1.8f;

    private Animator animator;
    private bool stopPending;
    private float stopTimer;

    private void Awake()
    {
        RefreshAnimator();
    }

    private void OnEnable()
    {
        movement.OnMoveStarted += HandleMoveStarted;
        movement.OnMoveFinished += HandleMoveFinished;
    }

    private void OnDisable()
    {
        movement.OnMoveStarted -= HandleMoveStarted;
        movement.OnMoveFinished -= HandleMoveFinished;
    }

    public void RefreshAnimator()
    {
        animator = visual.GetComponentInChildren<Animator>();
    }

    private void HandleMoveStarted()
    {
        stopPending = false;
        SetRunning(true);
    }

    private void HandleMoveFinished()
    {
        stopPending = true;
        stopTimer = stopGraceTime;
    }

    private void Update()
    {
        if (!stopPending)
        {
            return;
        }

        stopTimer -= Time.deltaTime;
        if (stopTimer <= 0f)
        {
            stopPending = false;
            SetRunning(false);
        }
    }

    private void SetRunning(bool running)
    {
        if (animator == null)
        {
            return;
        }

        animator.SetBool(IsMovingHash, running);
        animator.SetFloat(SprintSpeedHash, sprintSpeed);
    }
}