using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    Transform player;
    NavMeshAgent agent;
    const string PLAYER_STRING = "Player";

    void Awake() { agent = GetComponent<NavMeshAgent>(); }

    void Start()
    {
        PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
        if (health) player = health.transform;
    }

    void Update()
    {
        if (!player || !agent || !agent.isOnNavMesh) return;
        agent.SetDestination(player.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_STRING))
        {
            EnemyHealth enemyHealth = GetComponent<EnemyHealth>();
            if (enemyHealth) enemyHealth.SelfDestruct();
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth) playerHealth.TakeDamage(1);
        }
    }
}
