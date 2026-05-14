using UnityEngine;
using Mirror;
using System;

namespace HappyIsland.Core
{
    public enum GamePhase { Day, Dusk, Night, Dawn }
    public enum Difficulty { Casual, Normal, Hard }

    public class GameManager : NetworkBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Day/Night Settings")]
        [SyncVar] public float dayDuration = 360f;
        [SyncVar] public float duskDuration = 60f;
        [SyncVar] public float nightDuration = 180f;
        [SyncVar] public float dawnDuration = 30f;

        [Header("Current State")]
        [SyncVar] public GamePhase currentPhase = GamePhase.Day;
        [SyncVar] public float phaseTimer = 0f;
        [SyncVar] public int dayNumber = 1;
        [SyncVar] public Difficulty difficulty = Difficulty.Normal;

        [Header("Events")]
        public event Action<GamePhase> OnPhaseChanged;
        public event Action<int> OnDayChanged;
        public event Action OnGameWon;

        private float currentPhaseDuration;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            SetPhase(GamePhase.Day);
        }

        void Update()
        {
            if (!isServer) return;

            phaseTimer += Time.deltaTime;

            if (phaseTimer >= currentPhaseDuration)
            {
                AdvancePhase();
            }
        }

        [Server]
        void AdvancePhase()
        {
            switch (currentPhase)
            {
                case GamePhase.Day:
                    SetPhase(GamePhase.Dusk);
                    break;
                case GamePhase.Dusk:
                    SetPhase(GamePhase.Night);
                    break;
                case GamePhase.Night:
                    SetPhase(GamePhase.Dawn);
                    break;
                case GamePhase.Dawn:
                    dayNumber++;
                    OnDayChanged?.Invoke(dayNumber);
                    SetPhase(GamePhase.Day);
                    break;
            }
        }

        [Server]
        void SetPhase(GamePhase newPhase)
        {
            currentPhase = newPhase;
            phaseTimer = 0f;

            switch (newPhase)
            {
                case GamePhase.Day:
                    currentPhaseDuration = dayDuration * GetDifficultyMultiplier();
                    break;
                case GamePhase.Dusk:
                    currentPhaseDuration = duskDuration;
                    break;
                case GamePhase.Night:
                    currentPhaseDuration = nightDuration;
                    break;
                case GamePhase.Dawn:
                    currentPhaseDuration = dawnDuration;
                    break;
            }

            RpcPhaseChanged(newPhase);
        }

        [ClientRpc]
        void RpcPhaseChanged(GamePhase newPhase)
        {
            OnPhaseChanged?.Invoke(newPhase);
        }

        float GetDifficultyMultiplier()
        {
            return difficulty switch
            {
                Difficulty.Casual => 1.33f,
                Difficulty.Normal => 1f,
                Difficulty.Hard => 0.83f,
                _ => 1f
            };
        }

        [Server]
        public void SetDifficulty(Difficulty newDifficulty)
        {
            difficulty = newDifficulty;
        }

        [Server]
        public void TriggerVictory()
        {
            RpcGameWon();
        }

        [ClientRpc]
        void RpcGameWon()
        {
            OnGameWon?.Invoke();
        }

        public float GetPhaseProgress()
        {
            return phaseTimer / currentPhaseDuration;
        }

        public string GetPhaseName()
        {
            string key = currentPhase switch
            {
                GamePhase.Day => "day",
                GamePhase.Dusk => "dusk",
                GamePhase.Night => "night",
                GamePhase.Dawn => "dawn",
                _ => "day"
            };
            return LocalizationManager.Instance?.GetText(key) ?? key;
        }
    }
}
