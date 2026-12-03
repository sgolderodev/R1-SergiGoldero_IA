using UnityEngine;

public class Flock : MonoBehaviour
{
    [HideInInspector] public FlockManager manager;

    float speed;
    float speedTimer;

    void Update()
    {
        speedTimer -= Time.deltaTime;
        if (speedTimer <= 0f)
        {
            speedTimer = Random.Range(0.5f, 2f);
            speed = Random.Range(manager.minSpeed, manager.maxSpeed);
        }

        Vector3 direction = ComputeDirection();
        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, target,
                                                  manager.rotationSpeed * Time.deltaTime);
        }
        float distanceToGoal = Vector3.Distance(transform.position, manager.Goal);
        float currentSpeed = distanceToGoal > manager.maxDistanceFromGoal
            ? speed * manager.catchUpMultiplier
            : speed;

        transform.Translate(0f, 0f, currentSpeed * Time.deltaTime);
    }

    Vector3 ComputeDirection()
    {
        Vector3 position = transform.position;
        Vector3 toGoal = manager.Goal - position;

        if (toGoal.magnitude > manager.maxDistanceFromGoal)
            return toGoal;

        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 cohesion = Vector3.zero;
        int neighbours = 0;

        foreach (Flock other in manager.Insects)
        {
            if (other == this) continue;

            Vector3 offset = position - other.transform.position;
            float distance = offset.magnitude;
            if (distance > manager.neighbourDistance) continue;

            neighbours++;
            alignment += other.transform.forward;
            cohesion += other.transform.position;

            if (distance < manager.separationDistance && distance > 0f)
                separation += offset.normalized * (1f - distance / manager.separationDistance);
        }

        Vector3 direction = toGoal.normalized * manager.goalWeight;

        if (neighbours > 0)
        {
            cohesion = cohesion / neighbours - position;
            alignment /= neighbours;

            direction += separation * manager.separationWeight
                       + alignment.normalized * manager.alignmentWeight
                       + cohesion.normalized * manager.cohesionWeight;
        }

        if (position.y < manager.minHeight)
            direction += Vector3.up * 2f;

        return direction;
    }
}