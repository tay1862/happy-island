using UnityEngine;
using Mirror;

namespace HappyIsland.Player
{
    public class PlayerStats : NetworkBehaviour
    {
        [Header("Stats")]
        [SyncVar(hook = nameof(OnHealthChanged))] public float health = 100f;
        [SyncVar(hook = nameof(OnFoodChanged))] public float food = 100f;
        [SyncVar(hook = nameof(OnWaterChanged))] public float water = 100f;
        [SyncVar(hook = nameof(OnStaminaChanged))] public float stamina = 100f;

        public float maxHealth = 100f;
        public float maxFood = 100f;
        public float maxWater = 100f;
        public float maxStamina = 100f;

        [Header("Decay Rates (per second)")]
        public float foodDecayRate = 0.5f;
        public float waterDecayRate = 0.7f;
        public float staminaRegenRate = 5f;
        public float staminaRunCost = 10f;

        [Header("Events")]
        public System.Action<float, float> OnHealthUpdated;
        public System.Action<float, float> OnFoodUpdated;
        public System.Action<float, float> OnWaterUpdated;
        public System.Action<float, float> OnStaminaUpdated;

        public bool IsAlive => health > 0;
        public bool IsStarving => food <= 0;
        public bool IsDehydrated => water <= 0;

        void Update()
        {
            if (!isServer) return;

            float deltaTime = Time.deltaTime;

            // Decay food and water
            food -= foodDecayRate * deltaTime;
            water -= waterDecayRate * deltaTime;

            // Health damage when starving/dehydrated
            if (IsStarving || IsDehydrated)
            {
                health -= 2f * deltaTime;
            }

            // Regenerate stamina when not running
            if (stamina < maxStamina)
            {
                stamina += staminaRegenRate * deltaTime;
            }

            // Clamp values
            health = Mathf.Clamp(health, 0, maxHealth);
            food = Mathf.Clamp(food, 0, maxFood);
            water = Mathf.Clamp(water, 0, maxWater);
            stamina = Mathf.Clamp(stamina, 0, maxStamina);

            // Check death
            if (health <= 0 && IsAlive)
            {
                Die();
            }
        }

        [Server]
        public void TakeDamage(float damage)
        {
            health -= damage;
            if (health < 0) health = 0;
        }

        [Server]
        public void Heal(float amount)
        {
            health = Mathf.Min(health + amount, maxHealth);
        }

        [Server]
        public void AddFood(float amount)
        {
            food = Mathf.Min(food + amount, maxFood);
        }

        [Server]
        public void AddWater(float amount)
        {
            water = Mathf.Min(water + amount, maxWater);
        }

        [Server]
        public void UseStamina(float amount)
        {
            stamina = Mathf.Max(stamina - amount, 0);
        }

        [Server]
        public bool HasStamina(float amount)
        {
            return stamina >= amount;
        }

        [Server]
        void Die()
        {
            RpcDie();
            
            // Apply death penalty based on difficulty
            var gameManager = Core.GameManager.Instance;
            float dropPercent = gameManager.difficulty switch
            {
                Core.Difficulty.Casual => 0.1f,
                Core.Difficulty.Normal => 0.25f,
                Core.Difficulty.Hard => 0.5f,
                _ => 0.25f
            };

            // Drop items
            var inventory = GetComponent<Core.Inventory>();
            if (inventory != null)
            {
                // TODO: Drop random items
            }

            // Respawn at bed or default spawn
            Invoke(nameof(Respawn), 3f);
        }

        [ClientRpc]
        void RpcDie()
        {
            // Show death UI
            Debug.Log("Player died!");
        }

        [Server]
        void Respawn()
        {
            health = maxHealth * 0.5f;
            food = maxFood * 0.5f;
            water = maxWater * 0.5f;
            stamina = maxStamina;

            // Move to spawn point
            var spawnPoint = FindObjectOfType<Networking.SpawnPoint>();
            if (spawnPoint != null)
            {
                RpcRespawn(spawnPoint.transform.position);
            }

            RpcRevive();
        }

        [ClientRpc]
        void RpcRespawn(Vector3 position)
        {
            transform.position = position;
        }

        [ClientRpc]
        void RpcRevive()
        {
            // Hide death UI
            Debug.Log("Player revived!");
        }

        // Sync hooks
        void OnHealthChanged(float oldValue, float newValue)
        {
            OnHealthUpdated?.Invoke(newValue, maxHealth);
        }

        void OnFoodChanged(float oldValue, float newValue)
        {
            OnFoodUpdated?.Invoke(newValue, maxFood);
        }

        void OnWaterChanged(float oldValue, float newValue)
        {
            OnWaterUpdated?.Invoke(newValue, maxWater);
        }

        void OnStaminaChanged(float oldValue, float newValue)
        {
            OnStaminaUpdated?.Invoke(newValue, maxStamina);
        }
    }
}
