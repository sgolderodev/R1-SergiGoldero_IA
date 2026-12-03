using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Is Far From Hive", story: "[Intruder] is farther than [ReturnRadius] from [Hive]", category: "Conditions", id: "adbd9e621b39cd84aeb51aaf91d37ef5")]
public partial class IsFarFromHiveCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Intruder;
    [SerializeReference] public BlackboardVariable<float> ReturnRadius;
    [SerializeReference] public BlackboardVariable<GameObject> Hive;

    public override bool IsTrue()
    {
        if (Intruder.Value == null)
            return true;

        Vector3 offset = Intruder.Value.transform.position - Hive.Value.transform.position;
        offset.y = 0f;

        return offset.magnitude > ReturnRadius.Value;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
