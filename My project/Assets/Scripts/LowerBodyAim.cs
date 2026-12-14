using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LowerBodyAim : MonoBehaviour
{
    [Header("Bones")]
    public Transform hips;
    public Transform spine;
    public Transform spine1;
    public Transform spine2;

    [Header("Settings")]
    public float followSpeed = 10f;
    [Tooltip("Max leg turn to the side in degrees")]
    public float maxSideYaw = 50f;
    [Tooltip("Max leg turn when walking backward")]
    public float maxBackYaw = 25f;
    [Range(0f, 1f)]
    [Tooltip("How much upper body counter-rotates so gun stays forward")]
    public float spineCounterWeight = 0.75f;

    private float currentHipYaw = 0f;
    private CharacterController cc;

    void Start()
    {
        cc = GetComponentInParent<CharacterController>();
    }

    void LateUpdate()
    {
        if (hips == null || cc == null) return;

        Vector3 vel = cc.velocity;
        vel.y = 0f;

        float targetYaw = 0f;

        if (vel.sqrMagnitude > 0.25f)
        {
            // Convert world velocity into character local space (Z = forward, X = right)
            Vector3 localVel = transform.InverseTransformDirection(vel);
            float rawYaw = Mathf.Atan2(localVel.x, localVel.z) * Mathf.Rad2Deg;

            if (localVel.z >= 0f)
            {
                // W / A / D: clamp side turn so waist doesn't twist too far
                targetYaw = Mathf.Clamp(rawYaw, -maxSideYaw, maxSideYaw);
            }
            else
            {
                // S / A+S / D+S: never spin 180°, keep a natural small angle
                float sideYaw = Mathf.Atan2(localVel.x, -localVel.z) * Mathf.Rad2Deg;
                targetYaw = Mathf.Clamp(sideYaw, -maxBackYaw, maxBackYaw);
            }
        }

        currentHipYaw = Mathf.Lerp(currentHipYaw, targetYaw, followSpeed * Time.deltaTime);

        if (Mathf.Abs(currentHipYaw) < 0.05f) return;

        // Rotate around the character's vertical up axis (not the tilted bone axis)
        Vector3 upAxis = transform.up;

        // 1. Turn hips/legs toward movement direction
        hips.rotation = Quaternion.AngleAxis(currentHipYaw, upAxis) * hips.rotation;

        // 2. Counter-rotate spine chain around vertical axis so torso + gun keep aiming forward
        float counter = -currentHipYaw * spineCounterWeight;
        float third = counter / 3f;

        if (spine != null)  spine.rotation  = Quaternion.AngleAxis(third, upAxis) * spine.rotation;
        if (spine1 != null) spine1.rotation = Quaternion.AngleAxis(third, upAxis) * spine1.rotation;
        if (spine2 != null) spine2.rotation = Quaternion.AngleAxis(third, upAxis) * spine2.rotation;
    }
}