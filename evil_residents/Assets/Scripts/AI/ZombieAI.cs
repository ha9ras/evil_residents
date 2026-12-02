using UnityEngine;
using UnityEngine.AI;
using Combat;

namespace AI
{
    public enum ZombieState { Idle, Chase, Attack }

    /// <summary>
    /// Zombie AI Brain — 3-state machine with NavMesh pathfinding.
    /// Idle → detects player → Chase → reaches player → Attack
    /// </summary>
    public class ZombieAI : MonoBehaviour
    {
        [Header("Detection")]
        [Tooltip("How far the zombie can detect the player.")]
        public float detectionRange = 3f;

        [Header("Combat")]
        [Tooltip("How close the zombie must be to attack.")]
        public float attackRange = 2f;
        public int attackDamage = 1;
        public float attackCooldown = 2f;

        [Header("Movement")]
        public float chaseSpeed = 2.5f;
        public float idleSpeed = 0.5f;

        [Header("Audio")]
        public AudioClip detectionSound;  // Screech when zombie spots you
        public AudioClip attackSound;     // Hit/slash sound
        private AudioSource audioSource;

        // Internal state
        private ZombieState currentState = ZombieState.Idle;
        private NavMeshAgent agent;
        private Transform playerTransform;
        private float lastAttackTime = -999f;
        private float pathUpdateTimer = 0f;

        // Procedural animation
        private float bobTimer = 0f;
        private Vector3 originalLocalPos;
        private bool hasOriginalPos = false;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            if (agent == null)
            {
                agent = gameObject.AddComponent<NavMeshAgent>();
            }

            agent.speed = idleSpeed;
            agent.stoppingDistance = attackRange * 0.8f;
            agent.angularSpeed = 120f;
            agent.acceleration = 8f;

            // Auto-create AudioSource
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;   // Full 3D sound
            audioSource.minDistance = 2f;
            audioSource.maxDistance = 20f;

            // Find the player
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                playerTransform = player.transform;
            }
            else
            {
                Debug.LogError($"[ZombieAI] {gameObject.name}: No PlayerController found in scene!");
            }
        }

        void Update()
        {
            if (playerTransform == null) return;

            float distToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            switch (currentState)
            {
                case ZombieState.Idle:
                    UpdateIdle(distToPlayer);
                    break;
                case ZombieState.Chase:
                    UpdateChase(distToPlayer);
                    break;
                case ZombieState.Attack:
                    UpdateAttack(distToPlayer);
                    break;
            }

            // Procedural walk animation
            ProceduralAnimation();
        }

        private void ProceduralAnimation()
        {
            // Find the mesh child to animate (the visual model, not the root)
            Transform meshChild = transform.childCount > 0 ? transform.GetChild(0) : null;
            if (meshChild == null) return;

            if (!hasOriginalPos)
            {
                originalLocalPos = meshChild.localPosition;
                hasOriginalPos = true;
            }

            bool isMoving = (currentState == ZombieState.Chase) && agent.velocity.sqrMagnitude > 0.1f;
            bool isAttacking = currentState == ZombieState.Attack;

            if (isMoving)
            {
                bobTimer += Time.deltaTime * 6f; // Speed of the bob cycle
                float bobY = Mathf.Sin(bobTimer) * 0.05f; // Vertical bob
                float swayZ = Mathf.Sin(bobTimer * 0.5f) * 3f; // Body sway/lean
                
                meshChild.localPosition = originalLocalPos + new Vector3(0, bobY, 0);
                meshChild.localRotation = Quaternion.Euler(10f, 0, swayZ); // Lean forward + sway
            }
            else if (isAttacking)
            {
                // Lunge forward on attack
                float attackPhase = (Time.time - lastAttackTime) / 0.3f;
                if (attackPhase < 1f)
                {
                    float lunge = Mathf.Sin(attackPhase * Mathf.PI) * 15f;
                    meshChild.localRotation = Quaternion.Euler(lunge, 0, 0);
                }
                else
                {
                    // Idle breathing
                    bobTimer += Time.deltaTime * 2f;
                    float breathe = Mathf.Sin(bobTimer) * 0.01f;
                    meshChild.localPosition = originalLocalPos + new Vector3(0, breathe, 0);
                    meshChild.localRotation = Quaternion.Euler(5f, 0, 0);
                }
            }
            else
            {
                // Idle: subtle breathing
                bobTimer += Time.deltaTime * 2f;
                float breathe = Mathf.Sin(bobTimer) * 0.01f;
                meshChild.localPosition = originalLocalPos + new Vector3(0, breathe, 0);
                meshChild.localRotation = Quaternion.identity;
            }
        }

        private void UpdateIdle(float distToPlayer)
        {
            // Transition: detect the player
            if (distToPlayer <= detectionRange)
            {
                currentState = ZombieState.Chase;
                agent.speed = chaseSpeed;
                Debug.Log($"<color=red>{gameObject.name} spotted the player! CHASING!</color>");

                // SCREECH! Loop until dead
                if (detectionSound != null && audioSource != null)
                {
                    audioSource.clip = detectionSound;
                    audioSource.loop = true;
                    audioSource.Play();
                }
            }
        }

        private void UpdateChase(float distToPlayer)
        {
            // Lost the player? Go back to idle
            if (distToPlayer > detectionRange * 1.5f)
            {
                currentState = ZombieState.Idle;
                agent.speed = idleSpeed;
                agent.ResetPath();
                return;
            }

            // Close enough to attack?
            if (distToPlayer <= attackRange)
            {
                currentState = ZombieState.Attack;
                agent.ResetPath();
                return;
            }

            // Update path periodically (not every frame for performance)
            pathUpdateTimer -= Time.deltaTime;
            if (pathUpdateTimer <= 0f)
            {
                agent.SetDestination(playerTransform.position);
                pathUpdateTimer = 0.3f;
            }

            // Face the player while chasing
            Vector3 lookDir = (playerTransform.position - transform.position);
            lookDir.y = 0;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(lookDir),
                    Time.deltaTime * 5f
                );
            }
        }

        private void UpdateAttack(float distToPlayer)
        {
            // Player ran away? Chase again!
            if (distToPlayer > attackRange * 1.5f)
            {
                currentState = ZombieState.Chase;
                agent.speed = chaseSpeed;
                return;
            }

            // Face the player
            Vector3 lookDir = (playerTransform.position - transform.position);
            lookDir.y = 0;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(lookDir),
                    Time.deltaTime * 10f
                );
            }

            // Attack on cooldown
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                lastAttackTime = Time.time;
                PerformAttack();
            }
        }

        private void PerformAttack()
        {
            Debug.Log($"<color=red>{gameObject.name} ATTACKS the player!</color>");

            // Attack sound
            if (attackSound != null && audioSource != null)
                audioSource.PlayOneShot(attackSound);

            // Deal damage to the player
            PlayerHealth playerHP = playerTransform.GetComponent<PlayerHealth>();
            if (playerHP == null)
                playerHP = playerTransform.GetComponentInChildren<PlayerHealth>();

            if (playerHP != null)
            {
                playerHP.TakeDamage(attackDamage);
            }
        }

        // Debug visualization in Scene view
        private void OnDrawGizmosSelected()
        {
            // Detection range (yellow)
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            // Attack range (red)
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
