using System;
using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{

    [SerializeField] private PlayerHitDetector playerHitDetector;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float deathDuration = 1f;
    [SerializeField] private LaneLayout laneLayout;

    public event Action<GamePhase> OnPhaseChanged;
    public GamePhase Phase { get; private set; } = GamePhase.Playing;

    public void SetPhase(GamePhase newPhase)
    {
        if (newPhase == Phase)
        {
            return;
        }

        Phase = newPhase;
        OnPhaseChanged?.Invoke(Phase);
    }

    private void OnEnable()
    {
        playerHitDetector.OnHitByHazard += HandlePlayerHit;
    }

    private void OnDisable()
    {
        playerHitDetector.OnHitByHazard -= HandlePlayerHit;
    }

    private void Update()
    {
        if (Phase != GamePhase.Playing || playerMovement.IsMoving)
        {
            return;
        }

        if (!laneLayout.LevelBounds.Contains(playerMovement.CurrentCell))
        {
            StartCoroutine(DeathRoutine());
            return;
        }

        if (!laneLayout.TryGetRow(playerMovement.CurrentCell.y, out LaneRow row) || row.Type != RowType.Water)
        {
            return;
        }

        if (playerHitDetector.IsOnPlatform())
        {
            return;
        }

        StartCoroutine(DeathRoutine());
    }

    private void HandlePlayerHit(Hazard hazard)
    {
        if (Phase != GamePhase.Playing)
        {
            return;
        }

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        SetPhase(GamePhase.Dying);
        yield return new WaitForSeconds(deathDuration);
        playerMovement.Respawn();
        SetPhase(GamePhase.Playing);
    }
}