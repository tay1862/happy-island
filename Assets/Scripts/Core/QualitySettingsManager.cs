using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace HappyIsland.Core
{
    public enum QualityLevel { Low, Medium, High, Ultra }

    public class QualitySettingsManager : MonoBehaviour
    {
        public static QualitySettingsManager Instance { get; private set; }

        [Header("URP Assets")]
        public UniversalRenderPipelineAsset lowQualityAsset;
        public UniversalRenderPipelineAsset mediumQualityAsset;
        public UniversalRenderPipelineAsset highQualityAsset;
        public UniversalRenderPipelineAsset ultraQualityAsset;

        [Header("Settings Per Quality")]
        public QualitySettingsData[] qualitySettings;

        [Header("Current")]
        public QualityLevel currentQuality = QualityLevel.Medium;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadSettings();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            ApplyQuality(currentQuality);
        }

        void LoadSettings()
        {
            int savedQuality = PlayerPrefs.GetInt("HappyIsland_Quality", (int)QualityLevel.Medium);
            currentQuality = (QualityLevel)savedQuality;
        }

        public void SetQuality(QualityLevel level)
        {
            currentQuality = level;
            PlayerPrefs.SetInt("HappyIsland_Quality", (int)level);
            ApplyQuality(level);
        }

        void ApplyQuality(QualityLevel level)
        {
            // Set URP asset
            UniversalRenderPipelineAsset asset = level switch
            {
                QualityLevel.Low => lowQualityAsset,
                QualityLevel.Medium => mediumQualityAsset,
                QualityLevel.High => highQualityAsset,
                QualityLevel.Ultra => ultraQualityAsset,
                _ => mediumQualityAsset
            };

            if (asset != null)
            {
                GraphicsSettings.defaultRenderPipeline = asset;
                QualitySettings.renderPipeline = asset;
            }

            // Apply settings
            if (qualitySettings != null && (int)level < qualitySettings.Length)
            {
                var settings = qualitySettings[(int)level];
                ApplySettingsData(settings);
            }

            Debug.Log($"Quality set to: {level}");
        }

        void ApplySettingsData(QualitySettingsData settings)
        {
            // Target framerate
            Application.targetFrameRate = settings.targetFPS;

            // Shadow settings
            QualitySettings.shadows = settings.shadowQuality;
            QualitySettings.shadowResolution = settings.shadowResolution;
            QualitySettings.shadowDistance = settings.shadowDistance;

            // Texture quality
            QualitySettings.masterTextureLimit = settings.textureQuality;

            // Anisotropic filtering
            QualitySettings.anisotropicFiltering = settings.anisotropicFiltering;

            // Anti-aliasing
            QualitySettings.antiAliasing = settings.antiAliasing;

            // VSync
            QualitySettings.vSyncCount = settings.vSync ? 1 : 0;

            // Particle quality
            // Set via particle systems or global shader keywords
        }

        public void AutoDetectQuality()
        {
            // Simple auto-detection based on device
            int systemMemory = SystemInfo.systemMemorySize;
            int graphicsMemory = SystemInfo.graphicsMemorySize;
            string graphicsDevice = SystemInfo.graphicsDeviceName;

            QualityLevel detectedLevel = QualityLevel.Medium;

            // Low-end detection
            if (systemMemory < 3000 || graphicsMemory < 1000)
            {
                detectedLevel = QualityLevel.Low;
            }
            // High-end detection
            else if (systemMemory > 6000 && graphicsMemory > 3000)
            {
                detectedLevel = QualityLevel.High;
            }

            // Specific device detection (mobile)
            #if UNITY_ANDROID || UNITY_IOS
            if (Application.platform == RuntimePlatform.Android)
            {
                // Android tier detection
                if (SystemInfo.processorCount <= 4)
                    detectedLevel = QualityLevel.Low;
            }
            #endif

            SetQuality(detectedLevel);
        }

        public string GetQualityName()
        {
            string key = currentQuality switch
            {
                QualityLevel.Low => "low",
                QualityLevel.Medium => "medium",
                QualityLevel.High => "high",
                QualityLevel.Ultra => "ultra",
                _ => "medium"
            };

            return LocalizationManager.Instance?.GetText(key) ?? currentQuality.ToString();
        }
    }

    [System.Serializable]
    public class QualitySettingsData
    {
        public string name;
        public int targetFPS = 30;
        
        [Header("Shadows")]
        public ShadowQuality shadowQuality = ShadowQuality.HardOnly;
        public ShadowResolution shadowResolution = ShadowResolution.Low;
        public float shadowDistance = 50f;
        
        [Header("Quality")]
        public int textureQuality = 1; // 0 = full, 1 = half, 2 = quarter
        public AnisotropicFiltering anisotropicFiltering = AnisotropicFiltering.Disable;
        public int antiAliasing = 0; // 0, 2, 4, 8
        public bool vSync = false;
        
        [Header("Effects")]
        public bool bloom = false;
        public bool postProcessing = false;
        public int particleQuality = 0; // 0 = low, 1 = medium, 2 = high
    }
}
