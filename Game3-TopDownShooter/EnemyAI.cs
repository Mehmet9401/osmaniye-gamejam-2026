using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;
    public int health = 100;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 5f;

    private Transform player;
    private NavMeshAgent agent;
    private float lastAttackTime;
    private enum State { Patrol, Chase, Attack }
    private State currentState = State.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Patrol:
                agent.speed = patrolSpeed;
                if (distanceToPlayer < detectionRange)
                    currentState = State.Chase;
                break;

            case State.Chase:
                agent.speed = chaseSpeed;
                agent.SetDestination(player.position);
                if (distanceToPlayer < attackRange)
                    currentState = State.Attack;
                else if (distanceToPlayer > detectionRange)
                    currentState = State.Patrol;
                break;

            case State.Attack:
                agent.ResetPath();
                transform.LookAt(player);
                if (Time.time - lastAttackTime >= attackCooldown)
                {
                    Attack();
                    lastAttackTime = Time.time;
                }
                if (distanceToPlayer > attackRange)
                    currentState = State.Chase;
                break;
        }
    }

    void Attack()
    {
        Debug.Log("Düşman saldırdı! Hasar: " + attackDamage);
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Düşman hasar aldı! Kalan can: " + health);
        if (health <= 0)
        {
            Debug.Log("Düşman öldürüldü!");
            Destroy(gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
