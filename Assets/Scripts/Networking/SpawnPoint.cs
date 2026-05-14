using UnityEngine;
using Mirror;

namespace HappyIsland.Networking
{
    public class SpawnPoint : NetworkBehaviour
    {
        [Header("Spawn Settings")]
        public bool isDefaultSpawn = false;
        public float spawnRadius = 2f;
        public bool randomizePosition = true;

        [Header("Visuals")]
        public GameObject visualPrefab;
        public ParticleSystem spawnEffect;

        void OnDrawGizmos()
        {
            Gizmos.color = isDefaultSpawn ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
            
            #if UNITY_EDITOR
            string label = isDefaultSpawn ? "Default Spawn" : "Spawn Point";
            UnityEditor.Handles.Label(transform.position + Vector3.up, label);
            #endif
        }

        public Vector3 GetSpawnPosition()
        {
            if (randomizePosition)
            {
                Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
                return transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);
            }
            return transform.position;
        }

        [Server]
        public void OnPlayerSpawned(NetworkIdentity player)
        {
            RpcPlaySpawnEffect();
        }

        [ClientRpc]
        void RpcPlaySpawnEffect()
        {
            if (spawnEffect != null)
            {
                spawnEffect.Play();
            }
        }
    }
}
