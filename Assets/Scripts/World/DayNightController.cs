using UnityEngine;
using HappyIsland.Core;

namespace HappyIsland.World
{
    public class DayNightController : MonoBehaviour
    {
        [Header("Lighting")]
        public Light sunLight;
        public Light moonLight;
        public AnimationCurve sunIntensityCurve;
        public AnimationCurve moonIntensityCurve;

        [Header("Sky Colors")]
        public Gradient skyColorDay;
        public Gradient skyColorNight;
        public Gradient fogColor;

        [Header("Environment")]
        public Material skyboxMaterial;
        public float dayAmbience = 1f;
        public float nightAmbience = 0.2f;

        [Header("References")]
        public Transform starsContainer;

        void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPhaseChanged += OnPhaseChanged;
            }
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPhaseChanged -= OnPhaseChanged;
            }
        }

        void Update()
        {
            if (GameManager.Instance == null) return;

            float phaseProgress = GameManager.Instance.GetPhaseProgress();
            UpdateLighting(phaseProgress);
        }

        void OnPhaseChanged(GamePhase phase)
        {
            // Trigger phase change effects
            switch (phase)
            {
                case GamePhase.Dusk:
                    ShowWarningMessage();
                    break;
                case GamePhase.Night:
                    StartNightEffects();
                    break;
                case GamePhase.Dawn:
                    StartDawnEffects();
                    break;
            }
        }

        void UpdateLighting(float progress)
        {
            GamePhase phase = GameManager.Instance.currentPhase;
            float timeOfDay = 0f;

            // Calculate time of day (0-1, where 0.5 is noon)
            switch (phase)
            {
                case GamePhase.Day:
                    timeOfDay = 0.25f + progress * 0.25f; // 0.25 to 0.5
                    break;
                case GamePhase.Dusk:
                    timeOfDay = 0.5f + progress * 0.15f; // 0.5 to 0.65
                    break;
                case GamePhase.Night:
                    timeOfDay = 0.65f + progress * 0.25f; // 0.65 to 0.9
                    break;
                case GamePhase.Dawn:
                    timeOfDay = 0.9f + progress * 0.1f; // 0.9 to 1.0 (wraps to 0)
                    break;
            }

            // Rotate sun
            if (sunLight != null)
            {
                float sunAngle = (timeOfDay - 0.5f) * 360f;
                sunLight.transform.rotation = Quaternion.Euler(sunAngle, 0, 0);
                sunLight.intensity = sunIntensityCurve.Evaluate(timeOfDay);
            }

            // Rotate moon (opposite to sun)
            if (moonLight != null)
            {
                float moonAngle = (timeOfDay + 0.5f) * 360f;
                moonLight.transform.rotation = Quaternion.Euler(moonAngle, 0, 0);
                moonLight.intensity = moonIntensityCurve.Evaluate(timeOfDay);
            }

            // Update skybox
            if (skyboxMaterial != null)
            {
                Color skyColor = Color.Lerp(
                    skyColorDay.Evaluate(timeOfDay),
                    skyColorNight.Evaluate(timeOfDay),
                    Mathf.Abs(timeOfDay - 0.5f) * 2f
                );
                skyboxMaterial.SetColor("_Tint", skyColor);
            }

            // Update fog
            RenderSettings.fogColor = fogColor.Evaluate(timeOfDay);
            RenderSettings.fogDensity = 0.01f + Mathf.Abs(timeOfDay - 0.5f) * 0.02f;

            // Ambient light
            RenderSettings.ambientIntensity = Mathf.Lerp(dayAmbience, nightAmbience, 
                Mathf.Abs(timeOfDay - 0.5f) * 2f);

            // Stars visibility
            if (starsContainer != null)
            {
                float starAlpha = Mathf.Clamp01((Mathf.Abs(timeOfDay - 0.5f) - 0.3f) * 5f);
                // Update star material alpha
            }
        }

        void ShowWarningMessage()
        {
            string message = LocalizationManager.Instance?.GetText("night_warning") 
                ?? "Return to base before night!";
            
            // Show in UI
            Debug.Log(message);
            // TODO: Show notification UI
        }

        void StartNightEffects()
        {
            // Play night ambience
            // Spawn enemies
            // Darker atmosphere
            Debug.Log("Night has fallen...");
        }

        void StartDawnEffects()
        {
            // Despawn enemies
            // Lighter atmosphere
            // Birds sounds
            Debug.Log("Dawn breaks!");
        }
    }
}
