using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepHipsInPlace : MonoBehaviour
{
    public Transform hips; // drag mixamorig:Hips here

    private float startX;
    private float startZ;

    void Start()
    {
        if (hips != null)
        {
            startX = hips.localPosition.x;
            startZ = hips.localPosition.z;
        }
    }

    void LateUpdate()
    {
        if (hips == null) return;

        // Lock only forward/back (Z) and left/right (X) movement.
        // Keep Y so jumping and crouching still move up/down.
        Vector3 p = hips.localPosition;
        p.x = startX;
        p.z = startZ;
        hips.localPosition = p;
    }
}