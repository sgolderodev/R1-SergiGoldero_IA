using UnityEngine;

public class FlockManager : MonoBehaviour
{
    [Header("Eixam")]
    public GameObject insectPrefab;
    public int insectCount = 20;
    public float spawnRadius = 1.5f;

    [Header("Límits")]
    public float maxDistanceFromGoal = 4f;
    public float minHeight = 0.5f;

    [Header("Velocitat")]
    public float minSpeed = 1.5f;
    public float maxSpeed = 3f;
    public float rotationSpeed = 4f;

    [Header("Regles de Reynolds")]
    public float neighbourDistance = 1.5f;
    public float separationDistance = 0.4f;
    public float separationWeight = 1.5f;
    public float alignmentWeight = 1f;
    public float cohesionWeight = 1f;
    public float goalWeight = 0.8f;

    [Header("Objectiu")]
    public float goalJitterRadius = 1f;
    public float goalChangeInterval = 2f;

    [Header("Líder")]
    public Transform leader;
    public float catchUpMultiplier = 1.8f;

    public Flock[] Insects { get; private set; }
    public Vector3 Goal { get; set; }

    float goalTimer;
    Vector3 goalOffset;

    void Start()
    {
        Goal = transform.position;

        Transform swarm = new GameObject("Swarm").transform;

        Insects = new Flock[insectCount];
        for (int i = 0; i < insectCount; i++)
        {
            Vector3 position = transform.position + Random.insideUnitSphere * spawnRadius;
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            GameObject insect = Instantiate(insectPrefab, position, rotation, swarm);

            Flock flock = insect.GetComponent<Flock>();
            flock.manager = this;
            Insects[i] = flock;
        }
    }

    void Update()
    {
        goalTimer -= Time.deltaTime;
        if (goalTimer <= 0f)
        {
            goalTimer = goalChangeInterval;
            goalOffset = Random.insideUnitSphere * goalJitterRadius;
        }

        Vector3 center = leader != null ? leader.position : transform.position;
        Goal = center + goalOffset;
    }
}