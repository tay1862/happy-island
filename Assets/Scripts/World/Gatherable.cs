using UnityEngine;
using Mirror;
using HappyIsland.Core;

namespace HappyIsland.World
{
    public class Gatherable : NetworkBehaviour
    {
        [Header("Resource Settings")]
        public string resourceItemID;
        public int baseYield = 1;
        public Core.ToolType requiredToolType = Core.ToolType.None;
        public int maxHealth = 3;

        [Header("Visuals")]
        public GameObject intactModel;
        public GameObject damagedModel;
        public GameObject destroyedModel;
        public ParticleSystem gatherParticles;
        public AudioClip gatherSound;

        [SyncVar] public int currentHealth;
        [SyncVar] public bool isDestroyed;

        void Start()
        {
            if (isServer)
            {
                currentHealth = maxHealth;
                isDestroyed = false;
            }
        }

        [Server]
        public void Gather()
        {
            if (isDestroyed) return;

            currentHealth--;

            if (currentHealth <= 0)
            {
                DestroyResource();
            }
            else
            {
                RpcOnDamaged();
            }

            RpcPlayEffects();
        }

        [Server]
        void DestroyResource()
        {
            isDestroyed = true;
            RpcOnDestroyed();
            
            // Respawn timer
            Invoke(nameof(Respawn), 300f); // 5 minutes respawn
        }

        [Server]
        void Respawn()
        {
            currentHealth = maxHealth;
            isDestroyed = false;
            RpcOnRespawned();
        }

        [ClientRpc]
        void RpcOnDamaged()
        {
            UpdateVisuals();
        }

        [ClientRpc]
        void RpcOnDestroyed()
        {
            UpdateVisuals();
            // Maybe spawn temporary debris
        }

        [ClientRpc]
        void RpcOnRespawned()
        {
            UpdateVisuals();
        }

        [ClientRpc]
        void RpcPlayEffects()
        {
            if (gatherParticles != null)
            {
                gatherParticles.Play();
            }

            if (gatherSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(gatherSound, transform.position);
            }

            // Screen shake for local player
            if (Camera.main != null)
            {
                // CameraShake.Instance?.Shake(0.1f, 0.1f);
            }
        }

        void UpdateVisuals()
        {
            if (intactModel != null) intactModel.SetActive(!isDestroyed && currentHealth == maxHealth);
            if (damagedModel != null) damagedModel.SetActive(!isDestroyed && currentHealth < maxHealth);
            if (destroyedModel != null) destroyedModel.SetActive(isDestroyed);
        }

        public string GetResourceName()
        {
            var item = ItemDatabase.Instance?.GetItem(resourceItemID);
            return item?.GetDisplayName() ?? resourceItemID;
        }

        void OnValidate()
        {
            if (string.IsNullOrEmpty(resourceItemID))
            {
                Debug.LogWarning($"Gatherable {name} has no resourceItemID assigned!");
            }
        }
    }
}
