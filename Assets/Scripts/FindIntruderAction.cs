using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Intruder", story: "Find [Intruder] within [DetectRadius] of [Hive]", category: "Action", id: "86401804f71c1bd041f07d7611bf479d")]
public partial class FindIntruderAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Intruder;
    [SerializeReference] public BlackboardVariable<float> DetectRadius;
    [SerializeReference] public BlackboardVariable<GameObject> Hive;

    protected override Status OnStart()
    {
        Vector3 hivePosition = Hive.Value.transform.position;
        GameObject closest = null;
        float closestDistance = DetectRadius.Value;

        FormationManager formation = UnityEngine.Object.FindFirstObjectByType<FormationManager>();
        if (formation != null)
            Check(formation.leader.gameObject, hivePosition, ref closest, ref closestDistance);

        foreach (FormationFollower follower in
                 UnityEngine.Object.FindObjectsByType<FormationFollower>(FindObjectsSortMode.None))
            Check(follower.gameObject, hivePosition, ref closest, ref closestDistance);

        if (closest == null)
            return Status.Failure;

        Intruder.Value = closest;
        return Status.Success;
    }

    static void Check(GameObject guard, Vector3 hivePosition,
                      ref GameObject closest, ref float closestDistance)
    {
        Vector3 offset = guard.transform.position - hivePosition;
        offset.y = 0f;
        float distance = offset.magnitude;

        if (distance < closestDistance)
        {
            closest = guard;
            closestDistance = distance;
        }
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

