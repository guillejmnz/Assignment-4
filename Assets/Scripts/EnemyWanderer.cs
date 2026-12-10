
using UnityEngine;
using UnityEngine.AI;

public class EnemyWanderer : MonoBehaviour
{
    public Transform player;
    public float catchDistance = 1.2f;
    public float wanderRadius = 10f;
    public float waitTime = 2f;

    private NavMeshAgent agent;
    private float timer;
    private bool hasDestination;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        timer = waitTime;
    }

    void Update()
    {
        if (player != null)
        {
            float distance = Vector3.Distance(
                transform.position, player.position);

            if (distance <= catchDistance)
            {
                GameManager.Instance.PlayerDied();
                return;
            }
        }

        if (!agent.isOnNavMesh)
            return;

        if (agent.pathPending)
            return;

        if (!hasDestination ||
            agent.remainingDistance <= agent.stoppingDistance)
        {
            timer += Time.deltaTime;

            if (timer >= waitTime)
            {
                ChooseRandomDestination();
                timer = 0f;
            }
        }
    }

    void ChooseRandomDestination()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomPoint = transform.position
                + Random.insideUnitSphere * wanderRadius;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                randomPoint, out hit, 3f, NavMesh.AllAreas))
            {
                NavMeshPath path = new NavMeshPath();

                if (agent.CalculatePath(hit.position, path) &&
                    path.status == NavMeshPathStatus.PathComplete)
                {
                    agent.SetPath(path);
                    hasDestination = true;
                    return;
                }
            }
        }
    }
}
