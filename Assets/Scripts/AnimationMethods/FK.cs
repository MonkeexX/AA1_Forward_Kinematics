using System.Collections.Generic;
using UnityEngine;

public static class FK
{
    public static void ApplyFK(
        List<Transform> joints,
        Vector3 worldAxis,
        float angle,
        int joint = 0
    )
    {
        Vector3 pivot = joints[joint].position;

        for (int index = joint + 1; index < joints.Count; index++)
        {
            Vector3 pseudoLink = joints[index].position - pivot;

            Vector3 newPseudoLink = Rotation3D.QuaternionRot(
                pseudoLink,
                angle,
                worldAxis
            );

            joints[index].position = pivot + newPseudoLink;
        }
    }
}
