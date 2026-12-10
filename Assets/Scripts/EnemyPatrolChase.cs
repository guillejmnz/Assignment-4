
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolChase : MonoBehaviour
{
    public Transform player;
    public Transform[] patrolPoints;

    public float detectionDistance = 6f;
    public float loseDistance = 10f;
    public float catchDistance = 2f;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    private NavMeshAgent agent;
    private int currentPoint = 0;
    private bool isChasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNextPoint();
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position);

        if (distance <= catchDistance)
        {
            GameManager.Instance.PlayerDied();
            return;
        }

        if (!isChasing && distance <= detectionDistance)
        {
            isChasing = true;
        }
        else if (isChasing && distance >= loseDistance)
        {
            isChasing = false;
            GoToNextPoint();
        }

        if (isChasing)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.speed = patrolSpeed;

            if (!agent.pathPending &&
                agent.remainingDistance <= agent.stoppingDistance)
            {
                GoToNextPoint();
            }
        }
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0 || !agent.isOnNavMesh)
            return;

        agent.SetDestination(
            patrolPoints[currentPoint].position);

        currentPoint =
            (currentPoint + 1) % patrolPoints.Length;
    }
}
