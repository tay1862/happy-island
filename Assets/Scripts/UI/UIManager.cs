using UnityEngine;
using UnityEngine.UI;
using HappyIsland.Core;
using HappyIsland.Player;

namespace HappyIsland.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Main UI")]
        public GameObject hudPanel;
        public GameObject menuPanel;
        public GameObject inventoryPanel;
        public GameObject craftingPanel;
        public GameObject gameOverPanel;
        public GameObject victoryPanel;

        [Header("HUD Elements")]
        public Slider healthBar;
        public Slider foodBar;
        public Slider waterBar;
        public Slider staminaBar;
        public Text dayText;
        public Text phaseText;
        public Text timeText;

        [Header("Mobile Controls")]
        public VirtualJoystick moveJoystick;
        public Button interactButton;
        public Button jumpButton;
        public Button inventoryButton;
        public Button craftButton;

        [Header("Notifications")]
        public GameObject notificationPrefab;
        public Transform notificationParent;

        private PlayerStats localPlayerStats;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            // Subscribe to game events
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPhaseChanged += OnPhaseChanged;
                GameManager.Instance.OnDayChanged += OnDayChanged;
                GameManager.Instance.OnGameWon += OnGameWon;
            }

            // Setup mobile buttons
            SetupMobileControls();

            // Show HUD
            ShowHUD();
        }

        void Update()
        {
            UpdateHUD();
        }

        void SetupMobileControls()
        {
            if (interactButton != null)
                interactButton.onClick.AddListener(OnInteractClicked);

            if (inventoryButton != null)
                inventoryButton.onClick.AddListener(ToggleInventory);

            if (craftButton != null)
                craftButton.onClick.AddListener(ToggleCrafting);
        }

        void OnInteractClicked()
        {
            // Trigger interact on local player
            var player = FindObjectOfType<PlayerController>();
            // Call interact method
        }

        void UpdateHUD()
        {
            if (localPlayerStats == null)
            {
                // Find local player
                var player = FindObjectOfType<PlayerController>();
                if (player != null && player.isLocalPlayer)
                {
                    localPlayerStats = player.GetComponent<PlayerStats>();
                    if (localPlayerStats != null)
                    {
                        localPlayerStats.OnHealthUpdated += (v, m) => UpdateBar(healthBar, v, m);
                        localPlayerStats.OnFoodUpdated += (v, m) => UpdateBar(foodBar, v, m);
                        localPlayerStats.OnWaterUpdated += (v, m) => UpdateBar(waterBar, v, m);
                        localPlayerStats.OnStaminaUpdated += (v, m) => UpdateBar(staminaBar, v, m);
                    }
                }
            }

            // Update time
            if (GameManager.Instance != null)
            {
                float progress = GameManager.Instance.GetPhaseProgress() * 100f;
                phaseText.text = GameManager.Instance.GetPhaseName();
                timeText.text = $"{progress:0}%";
            }
        }

        void UpdateBar(Slider slider, float value, float max)
        {
            if (slider != null)
            {
                slider.maxValue = max;
                slider.value = value;
            }
        }

        void OnPhaseChanged(GamePhase phase)
        {
            string phaseName = LocalizationManager.Instance?.GetText(
                phase.ToString().ToLower()
            ) ?? phase.ToString();

            ShowNotification($"{phaseName}");

            // Special warnings
            if (phase == GamePhase.Dusk)
            {
                string warning = LocalizationManager.Instance?.GetText("night_warning") 
                    ?? "Return to base!";
                ShowNotification(warning, Color.yellow);
            }
        }

        void OnDayChanged(int day)
        {
            string text = LocalizationManager.Instance?.GetText("day_count", day) 
                ?? $"Day {day}";
            dayText.text = text;
            ShowNotification(text, Color.cyan);
        }

        void OnGameWon()
        {
            ShowVictory();
        }

        public void ShowHUD()
        {
            hudPanel?.SetActive(true);
            menuPanel?.SetActive(false);
            inventoryPanel?.SetActive(false);
            craftingPanel?.SetActive(false);
            gameOverPanel?.SetActive(false);
            victoryPanel?.SetActive(false);
        }

        public void ShowMenu()
        {
            hudPanel?.SetActive(false);
            menuPanel?.SetActive(true);
        }

        public void ToggleInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            }
        }

        public void ToggleCrafting()
        {
            if (craftingPanel != null)
            {
                craftingPanel.SetActive(!craftingPanel.activeSelf);
            }
        }

        public void ShowGameOver()
        {
            hudPanel?.SetActive(false);
            gameOverPanel?.SetActive(true);
        }

        public void ShowVictory()
        {
            hudPanel?.SetActive(false);
            victoryPanel?.SetActive(true);

            string message = LocalizationManager.Instance?.GetText("victory") 
                ?? "Victory! You escaped!";
            
            var victoryText = victoryPanel?.GetComponentInChildren<Text>();
            if (victoryText != null)
                victoryText.text = message;
        }

        public void ShowNotification(string message, Color? color = null)
        {
            if (notificationPrefab == null || notificationParent == null) return;

            GameObject notif = Instantiate(notificationPrefab, notificationParent);
            Text text = notif.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.text = message;
                if (color.HasValue)
                    text.color = color.Value;
            }

            // Auto destroy
            Destroy(notif, 3f);
        }

        public void OnResumeClicked()
        {
            ShowHUD();
        }

        public void OnQuitClicked()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
