using UnityEngine;
using UnityEngine.AI;

// Eina de depuració: avisa quan un agent es desvia del seu camí amb l'eixam a prop.
public class AvoidanceDebugger : MonoBehaviour
{
    public NavMeshAgent agent;        // el fantasma
    public FlockManager swarm;        // el FlockManager del rusc
    public float nearDistance = 2f;   // distància a un insecte per considerar-lo a prop
    public float minDeviation = 15f;  // graus entre el camí i la direcció real
    public float logInterval = 0.5f;  // per no omplir la consola

    float logTimer;

    void Update()
    {
        if (agent == null || swarm == null || swarm.Insects == null) return;

        Vector3 origin = agent.transform.position;

        // Direcció del camí (sense evitació) i direcció real
        Vector3 pathDirection = agent.steeringTarget - origin;
        pathDirection.y = 0f;
        Vector3 actual = agent.velocity;
        actual.y = 0f;

        Debug.DrawRay(origin, pathDirection.normalized * 2f, Color.green);
        Debug.DrawRay(origin, actual.normalized * 2f, Color.red);

        // Insecte més proper
        float nearest = float.MaxValue;
        foreach (Flock insect in swarm.Insects)
        {
            Vector3 offset = insect.transform.position - origin;
            offset.y = 0f;
            nearest = Mathf.Min(nearest, offset.magnitude);
        }

        logTimer -= Time.deltaTime;
        if (logTimer > 0f || nearest > nearDistance) return;
        if (pathDirection.sqrMagnitude < 0.01f || actual.sqrMagnitude < 0.01f) return;

        float deviation = Vector3.Angle(pathDirection, actual);
        if (deviation < minDeviation) return;

        logTimer = logInterval;
        Debug.Log($"{agent.name} esquiva l'eixam: desviació {deviation:F0}°, insecte a {nearest:F1} m", agent);
    }
}