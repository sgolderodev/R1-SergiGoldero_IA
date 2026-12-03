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

    [Header("Perill: líder de l'eixam")]
    public Transform threat;
    public float panicRadius = 3f;
    public float calmRadius = 5f;
    public float escapeDistance = 4f;
    public float panicSpeedMultiplier = 1.8f;

    bool panicking;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        NavMeshAgent leader = formation.leader;
        
        if (threat != null && UpdatePanic(leader))
            return;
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

    bool UpdatePanic(NavMeshAgent leader)
    {
        Vector3 away = transform.position - threat.position;
        away.y = 0f;
        float distance = away.magnitude;

        if (!panicking && distance < panicRadius)
            panicking = true;
        else if (panicking && distance > calmRadius)
            panicking = false;

        if (!panicking)
            return false;

        agent.speed = leader.speed * panicSpeedMultiplier;

        timer -= Time.deltaTime;
        if (timer > 0f)
            return true;
        timer = repathInterval;

        Vector3 target = transform.position + away.normalized * escapeDistance;
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, sampleDistance, NavMesh.AllAreas))
            agent.SetDestination(hit.position);

        return true;
    }
}