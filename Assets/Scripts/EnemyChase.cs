
using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public Transform player;
    public Transform room2Destination;

    public float catchDistance = 2f;
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 2.5f;
    public float detectionDistance = 15f;
    public float wanderRadius = 8f;
    public float waitTime = 1f;

    private NavMeshAgent agent;
    private bool activated = false;
    private bool chasing = false;
    private float timer = 0f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        if (agent.isOnNavMesh && !activated)
        {
            agent.isStopped = true;
        }
    }

    void Update()
    {
        if (!activated || player == null ||
            !agent.isOnNavMesh)
            return;

        bool visible = CanSeePlayer();

        if (visible)
        {
            float distance = Vector3.Distance(
                transform.position,
                player.position);

            if (distance <= catchDistance)
            {
                GameManager.Instance.PlayerDied();
                return;
            }

            chasing = true;
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
            timer = 0f;
        }
        else
        {
            agent.speed = patrolSpeed;

            if (chasing)
            {
                chasing = false;
                agent.ResetPath();
                ChooseRandomDestination();
                timer = 0f;
            }

            if (!agent.pathPending &&
                (!agent.hasPath ||
                 agent.remainingDistance <=
                 agent.stoppingDistance ||
                 agent.pathStatus !=
                 NavMeshPathStatus.PathComplete))
            {
                timer += Time.deltaTime;

                if (timer >= waitTime)
                {
                    ChooseRandomDestination();
                    timer = 0f;
                }
            }
        }
    }

    public void StartChasing()
    {
        if (activated || !agent.isOnNavMesh)
            return;

        activated = true;
        agent.isStopped = false;
        agent.speed = patrolSpeed;

        if (room2Destination != null)
        {
            if (!TryMoveTo(room2Destination.position))
                ChooseRandomDestination();
        }
        else
        {
            ChooseRandomDestination();
        }
    }

    bool CanSeePlayer()
    {
        Vector3 origin = transform.position
            + Vector3.up * 0.3f;

        Vector3 target = player.position
            + Vector3.up * 0.3f;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        if (distance > detectionDistance)
            return false;

        if (distance < 0.01f)
            return true;

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            direction.normalized,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
                continue;

            if (hit.transform == player ||
                hit.transform.IsChildOf(player))
                continue;

            return false;
        }

        return true;
    }

    void ChooseRandomDestination()
    {
        Vector3 center = room2Destination != null
            ? room2Destination.position
            : transform.position;

        for (int i = 0; i < 30; i++)
        {
            Vector2 random = Random.insideUnitCircle
                * wanderRadius;

            Vector3 destination = center +
                new Vector3(random.x, 0f, random.y);

            if (TryMoveTo(destination))
                return;
        }
    }

    bool TryMoveTo(Vector3 destination)
    {
        NavMeshHit hit;

        if (!NavMesh.SamplePosition(
            destination, out hit, 2f, agent.areaMask))
            return false;

        NavMeshPath path = new NavMeshPath();

        if (!agent.CalculatePath(hit.position, path))
            return false;

        if (path.status != NavMeshPathStatus.PathComplete)
            return false;

        return agent.SetPath(path);
    }
}
