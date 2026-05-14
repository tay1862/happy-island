using UnityEngine;
using Mirror;
using HappyIsland.Player;

namespace HappyIsland.Enemies
{
    public enum EnemyState { Idle, Patrol, Chase, Attack, Dead }

    [RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
    public class Enemy : NetworkBehaviour
    {
        [Header("Stats")]
        public string enemyName = "Glow-Wolf";
        public float maxHealth = 50f;
        public float damage = 10f;
        public float attackRange = 2f;
        public float chaseRange = 15f;
        public float moveSpeed = 4f;
        public float attackCooldown = 1.5f;

        [Header("AI")]
        public float patrolRadius = 10f;
        public float patrolWaitTime = 3f;

        [SyncVar] public float currentHealth;
        [SyncVar] public EnemyState currentState = EnemyState.Idle;

        private UnityEngine.AI.NavMeshAgent agent;
        private Transform target;
        private float lastAttackTime;
        private Vector3 spawnPosition;

        void Awake()
        {
            agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            spawnPosition = transform.position;
        }

        void Start()
        {
            if (isServer)
            {
                currentHealth = maxHealth;
                agent.speed = moveSpeed;
            }
        }

        void Update()
        {
            if (!isServer) return;

            switch (currentState)
            {
                case EnemyState.Idle:
                    UpdateIdle();
                    break;
                case EnemyState.Patrol:
                    UpdatePatrol();
                    break;
                case EnemyState.Chase:
                    UpdateChase();
                    break;
                case EnemyState.Attack:
                    UpdateAttack();
                    break;
            }

            // Find nearest player
            FindTarget();
        }

        [Server]
        void FindTarget()
        {
            if (target != null) return;

            float closestDistance = chaseRange;
            PlayerController closestPlayer = null;

            foreach (var player in FindObjectsOfType<PlayerController>())
            {
                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlayer = player;
                }
            }

            if (closestPlayer != null)
            {
                target = closestPlayer.transform;
                currentState = EnemyState.Chase;
            }
        }

        [Server]
        void UpdateIdle()
        {
            // Wait then start patrol
            if (Random.value < 0.01f)
            {
                SetPatrolDestination();
                currentState = EnemyState.Patrol;
            }
        }

        [Server]
        void UpdatePatrol()
        {
            if (!agent.hasPath || agent.remainingDistance < 0.5f)
            {
                currentState = EnemyState.Idle;
            }
        }

        [Server]
        void UpdateChase()
        {
            if (target == null)
            {
                currentState = EnemyState.Idle;
                return;
            }

            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (distanceToTarget > chaseRange * 1.5f)
            {
                // Lost target
                target = null;
                currentState = EnemyState.Idle;
                return;
            }

            if (distanceToTarget <= attackRange)
            {
                currentState = EnemyState.Attack;
                return;
            }

            agent.SetDestination(target.position);
        }

        [Server]
        void UpdateAttack()
        {
            if (target == null)
            {
                currentState = EnemyState.Idle;
                return;
            }

            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (distanceToTarget > attackRange * 1.2f)
            {
                currentState = EnemyState.Chase;
                return;
            }

            // Face target
            transform.LookAt(target);

            // Attack
            if (Time.time > lastAttackTime + attackCooldown)
            {
                PerformAttack();
                lastAttackTime = Time.time;
            }
        }

        [Server]
        void PerformAttack()
        {
            RpcAttackAnimation();

            // Deal damage
            var playerStats = target.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                float difficultyMultiplier = Core.GameManager.Instance.difficulty switch
                {
                    Core.Difficulty.Casual => 0.5f,
                    Core.Difficulty.Normal => 1f,
                    Core.Difficulty.Hard => 1.5f,
                    _ => 1f
                };

                playerStats.TakeDamage(damage * difficultyMultiplier);
            }
        }

        [ClientRpc]
        void RpcAttackAnimation()
        {
            // Play attack animation
            // Play attack sound
        }

        [Server]
        void SetPatrolDestination()
        {
            Vector3 randomPoint = spawnPosition + Random.insideUnitSphere * patrolRadius;
            randomPoint.y = spawnPosition.y;
            agent.SetDestination(randomPoint);
        }

        [Server]
        public void TakeDamage(float damage)
        {
            currentHealth -= damage;

            if (currentHealth <= 0)
            {
                Die();
            }
            else
            {
                RpcOnHit();
            }
        }

        [Server]
        void Die()
        {
            currentState = EnemyState.Dead;
            RpcOnDeath();

            // Drop loot
            DropLoot();

            // Destroy after delay
            Invoke(nameof(Despawn), 5f);
        }

        [Server]
        void DropLoot()
        {
            // Spawn loot items
            // Rare chance for boat engine on night 3+
        }

        [Server]
        void Despawn()
        {
            NetworkServer.Destroy(gameObject);
        }

        [ClientRpc]
        void RpcOnHit()
        {
            // Play hit effect
            // Flash red
        }

        [ClientRpc]
        void RpcOnDeath()
        {
            // Play death animation
            // Play death sound
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, chaseRange);
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
