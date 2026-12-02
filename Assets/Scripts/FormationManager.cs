using UnityEngine;
using UnityEngine.AI;

public class FormationManager : MonoBehaviour
{
    public NavMeshAgent leader;

    public Vector3[] slotOffsets =
    {
        new Vector3(-1.5f, 0f, -1.5f),
        new Vector3( 1.5f, 0f, -1.5f),
        new Vector3( 0f,   0f, -3f)
    };

    public Vector3 GetSlotPosition(int slotIndex)
    {
        return leader.transform.TransformPoint(slotOffsets[slotIndex]);
    }
}