using UnityEngine;
using UnityEngine.AI;

public class SwarmChase : MonoBehaviour
{
    [SerializeField] Transform target;
    NavMeshAgent agent;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = SwarmStats.MoveSpeed;
        agent.acceleration = 100;

    }

    private void Update()
    {
        agent.SetDestination(target.position);
    }

}
