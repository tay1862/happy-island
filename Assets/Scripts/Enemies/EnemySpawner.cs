using UnityEngine;
using Mirror;
using System.Collections.Generic;
using HappyIsland.Core;

namespace HappyIsland.Enemies
{
    public class EnemySpawner : NetworkBehaviour
    {
        [System.Serializable]
        public class SpawnData
        {
            public GameObject enemyPrefab;
            public int maxCount = 5;
            public float spawnChance = 0.3f;
            public int minDay = 1;
            public bool bossOnly = false;
        }

        [Header("Spawn Settings")]
        public List<SpawnData> enemyTypes = new List<SpawnData>();
        public float spawnRadius = 50f;
        public float spawnInterval = 5f;
        public int maxTotalEnemies = 20;

        [Header("Night Settings")]
        public bool spawnOnlyAtNight = true;
        public bool despawnAtDay = true;

        private List<Enemy> spawnedEnemies = new List<Enemy>();
        private float lastSpawnTime;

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
            if (!isServer) return;
            if (spawnOnlyAtNight && GameManager.Instance.currentPhase != GamePhase.Night) return;

            if (Time.time > lastSpawnTime + spawnInterval)
            {
                TrySpawn();
                lastSpawnTime = Time.time;
            }
        }

        [Server]
        void OnPhaseChanged(GamePhase phase)
        {
            if (phase == GamePhase.Night)
            {
                // Boost spawn rate at night start
                SpawnInitialWave();
            }
            else if (despawnAtDay && phase == GamePhase.Dawn)
            {
                DespawnAll();
            }
        }

        [Server]
        void SpawnInitialWave()
        {
            int spawnCount = GameManager.Instance.difficulty switch
            {
                Difficulty.Casual => 3,
                Difficulty.Normal => 5,
                Difficulty.Hard => 8,
                _ => 5
            };

            // Boss spawn check (night 3+ on Normal, night 2+ on Hard)
            bool spawnBoss = false;
            if (GameManager.Instance.difficulty == Difficulty.Normal && GameManager.Instance.dayNumber >= 3)
                spawnBoss = true;
            if (GameManager.Instance.difficulty == Difficulty.Hard && GameManager.Instance.dayNumber >= 2)
                spawnBoss = true;

            for (int i = 0; i < spawnCount; i++)
            {
                TrySpawn();
            }

            if (spawnBoss)
            {
                SpawnBoss();
            }
        }

        [Server]
        void TrySpawn()
        {
            if (spawnedEnemies.Count >= maxTotalEnemies) return;

            // Select enemy type based on day and chance
            SpawnData selectedType = null;
            foreach (var type in enemyTypes)
            {
                if (GameManager.Instance.dayNumber >= type.minDay && 
                    !type.bossOnly &&
                    Random.value < type.spawnChance)
                {
                    selectedType = type;
                    break;
                }
            }

            if (selectedType == null) return;

            // Check if at max for this type
            int countOfType = spawnedEnemies.FindAll(e => e.name.Contains(selectedType.enemyPrefab.name)).Count;
            if (countOfType >= selectedType.maxCount) return;

            // Find spawn position
            Vector3 spawnPos = GetSpawnPosition();
            if (spawnPos == Vector3.zero) return;

            // Spawn
            GameObject enemy = Instantiate(selectedType.enemyPrefab, spawnPos, Quaternion.identity);
            NetworkServer.Spawn(enemy);

            Enemy enemyComponent = enemy.GetComponent<Enemy>();
            if (enemyComponent != null)
            {
                spawnedEnemies.Add(enemyComponent);
                enemyComponent.GetComponent<NetworkIdentity>().sceneId = 0;
            }
        }

        [Server]
        void SpawnBoss()
        {
            SpawnData bossData = enemyTypes.Find(e => e.bossOnly);
            if (bossData == null) return;

            Vector3 spawnPos = GetSpawnPosition();
            GameObject boss = Instantiate(bossData.enemyPrefab, spawnPos, Quaternion.identity);
            NetworkServer.Spawn(boss);

            // Notify players
            RpcBossSpawned();
        }

        [ClientRpc]
        void RpcBossSpawned()
        {
            string message = LocalizationManager.Instance?.GetText("enemy_approaching") 
                ?? "A powerful enemy approaches!";
            Debug.Log(message);
            // Show boss warning UI
        }

        [Server]
        Vector3 GetSpawnPosition()
        {
            // Spawn at edge of spawn radius, away from players
            Vector2 randomCircle = Random.insideUnitCircle.normalized * spawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            // Check if valid (not in water, not too close to players)
            // TODO: Raycast down to find ground, check water

            return spawnPos;
        }

        [Server]
        void DespawnAll()
        {
            foreach (var enemy in spawnedEnemies)
            {
                if (enemy != null)
                {
                    NetworkServer.Destroy(enemy.gameObject);
                }
            }
            spawnedEnemies.Clear();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
    }
}
