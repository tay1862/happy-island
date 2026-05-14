using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace HappyIsland.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Scene Names")]
        public string mainMenuScene = "MainMenu";
        public string gameScene = "Game";
        public string loadingScene = "Loading";

        public event Action<float> OnLoadingProgress;
        public event Action OnSceneLoaded;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void LoadMainMenu()
        {
            LoadScene(mainMenuScene);
        }

        public void LoadGame()
        {
            LoadScene(gameScene);
        }

        void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        System.Collections.IEnumerator LoadSceneAsync(string sceneName)
        {
            // Show loading screen
            // TODO: Show loading UI

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            operation.allowSceneActivation = false;

            while (!operation.isDone)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f);
                OnLoadingProgress?.Invoke(progress);

                if (operation.progress >= 0.9f)
                {
                    operation.allowSceneActivation = true;
                }

                yield return null;
            }

            OnSceneLoaded?.Invoke();
        }

        public void ReloadCurrentScene()
        {
            string currentScene = SceneManager.GetActiveScene().name;
            LoadScene(currentScene);
        }

        public void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
