using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public PlayerController player;        // for crouch eye height
    public float fallbackHeight = 1.6f;

    [Header("Orbit")]
    public float distance = 5f;
    public float aimDistance = 2.2f;
    public float minPitch = -30f;
    public float maxPitch = 65f;
    public float sensitivity = 2.5f;
    public bool invertY = false;
    public float aimSensitivityMultiplier = 0.55f;

    [Header("Shoulder Offset")]
    public Vector3 normalOffset = new Vector3(0.55f, 0f, 0f);
    public Vector3 aimOffset    = new Vector3(0.7f, 0f, 0f);

    [Header("FOV")]
    public float normalFov = 60f;
    public float aimFov = 40f;
    public float fovLerpSpeed = 12f;

    [Header("Collision")]
    public LayerMask collisionLayers;
    public float collisionRadius = 0.3f;
    public float collisionPadding = 0.1f;

    [Header("Cursor")]
    public bool lockCursorOnStart = true;

    public bool IsAiming { get; set; }

    private Camera cam;
    private float yaw;
    private float pitch = 10f;
    private float currentDistance;

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
    }

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
        currentDistance = distance;
        if (lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // ---- 1. Mouse look (only when cursor locked) -------------------
        bool inputEnabled = Cursor.lockState == CursorLockMode.Locked;
        if (inputEnabled)
        {
            float sens = sensitivity * (IsAiming ? aimSensitivityMultiplier : 1f);
            
            yaw += Input.GetAxis("Mouse X") * sens;
            
            // --- THIS IS THE NEW INVERT Y LOGIC ---
            float yInput = Input.GetAxis("Mouse Y") * (invertY ? -1f : 1f);
            pitch -= yInput * sens;
            // --------------------------------------
            
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // ---- 2. Pivot ---------------------------------------------------
        float eye   = player != null ? player.CurrentEyeHeight : fallbackHeight;
        Vector3 pivot = target.position + Vector3.up * eye;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        float desiredDist = IsAiming ? aimDistance : distance;
        currentDistance = Mathf.Lerp(currentDistance, desiredDist, 12f * Time.deltaTime);

        Vector3 shoulder = Quaternion.Euler(0f, yaw, 0f) * (IsAiming ? aimOffset : normalOffset);
        Vector3 pivotPos = pivot + shoulder;
        Vector3 dir      = -(rotation * Vector3.forward);
        Vector3 desired  = pivotPos + dir * currentDistance;

        // ---- 3. Collision ----------------------------------------------
        if (Physics.SphereCast(pivotPos, collisionRadius, dir, out RaycastHit hit,
                               currentDistance, collisionLayers, QueryTriggerInteraction.Ignore))
        {
            desired = pivotPos + dir * Mathf.Max(hit.distance - collisionPadding, 0.4f);
        }

        transform.position = desired;
        transform.rotation = rotation;

        // ---- 4. FOV zoom ------------------------------------------------
        if (cam != null)
        {
            float targetFov = IsAiming ? aimFov : normalFov;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, fovLerpSpeed * Time.deltaTime);
        }
    }

    /// <summary>Returns the world point the camera is looking at (ignores the player).</summary>
    public Vector3 GetAimPoint(float maxDistance)
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var h in hits)
        {
            if (target != null && h.transform.IsChildOf(target.root)) continue;
            return h.point;
        }
        return ray.GetPoint(maxDistance);
    }
}