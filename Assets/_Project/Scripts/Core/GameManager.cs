using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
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
}