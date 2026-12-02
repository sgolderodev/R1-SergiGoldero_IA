using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FormationFollower : MonoBehaviour
{
    public FormationManager formation;
    public int slotIndex;

    public float repathInterval = 0.15f;
    public float catchUpDistance = 3f;
    public float catchUpMultiplier = 1.6f;
    public float sampleDistance = 2f;

    NavMeshAgent agent;
    float timer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        NavMeshAgent leader = formation.leader;
        Vector3 slot = formation.GetSlotPosition(slotIndex);

        Vector3 toSlot = slot - transform.position;
        toSlot.y = 0f;
        float distanceToSlot = toSlot.magnitude;

        float t = Mathf.Clamp01(distanceToSlot / catchUpDistance);
        agent.speed = leader.speed * Mathf.Lerp(1f, catchUpMultiplier, t);

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = repathInterval;

        if (NavMesh.SamplePosition(slot, out NavMeshHit hit, sampleDistance, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        else
            agent.SetDestination(leader.transform.position);
    }
}