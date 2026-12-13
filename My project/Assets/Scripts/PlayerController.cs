using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    public Transform meshRoot;              // optional visual root
    public PlayerWeapons weapons;
    public Animator animator;               // optional

    [Header("Speeds (m/s)")]
    public float walkSpeed = 2.0f;          // Left Shift held
    public float runSpeed = 6.0f;           // default
    public float crouchSpeed = 1.3f;
    public float aimSpeedMultiplier = 0.55f;
    public float acceleration = 14f;
    public float airAcceleration = 4f;

    [Header("Jump / Gravity")]
    public float gravity = -22f;
    public float jumpHeight = 1.4f;
    public float coyoteTime = 0.12f;
    public float jumpBuffer = 0.12f;

    [Header("Crouch (Left Ctrl)")]
    public float standHeight = 1.85f;
    public float crouchHeight = 1.1f;
    public float standEye = 1.65f;
    public float crouchEye = 0.95f;
    public float crouchLerpSpeed = 12f;
    public LayerMask ceilingMask;

    [Header("Slide (C while running)")]
    public float slideSpeed = 10f;
    public float slideDuration = 0.9f;
    public float slideCooldown = 1.2f;
    public float slideMinSpeed = 4.5f;
    public float slideEndSpeed = 2.5f;

    [Header("Rotation")]
    public bool rotateToMoveDirection = true;
    public float turnSpeed = 14f;

    // ---- Public read-only state ----
    public float CurrentEyeHeight { get; private set; }
    public float CurrentSpeed => horizontalVelocity.magnitude;
    public bool IsCrouching { get; private set; }
    public bool IsSliding => sliding;
    public bool IsGrounded => controller != null && controller.isGrounded;

    // ---- Internals ----
    private CharacterController controller;
    private Vector3 horizontalVelocity;
    private Vector3 slideDirection;
    private float verticalVelocity;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float slideTimer;
    private float slideCooldownTimer;
    private bool sliding;
    private bool crouchHeld;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        controller.height = standHeight;
        controller.center = new Vector3(0f, standHeight * 0.5f, 0f);
        CurrentEyeHeight = standEye;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
        if (weapons == null) weapons = GetComponent<PlayerWeapons>();
    }

    void Update()
    {
        bool canControl = Cursor.lockState == CursorLockMode.Locked;

        // ---- timers -----------------------------------------------------
        if (coyoteTimer > 0f) coyoteTimer -= Time.deltaTime;
        if (jumpBufferTimer > 0f) jumpBufferTimer -= Time.deltaTime;
        if (slideCooldownTimer > 0f) slideCooldownTimer -= Time.deltaTime;

        // ---- read input -------------------------------------------------
        Vector2 moveInput = Vector2.zero;
        bool walkModifier = false;
        bool slidePressed = false;
        bool jumpPressed = false;

        if (canControl)
        {
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            walkModifier  = Input.GetKey(KeyCode.LeftShift);
            crouchHeld    = Input.GetKey(KeyCode.LeftControl);
            slidePressed  = Input.GetKeyDown(KeyCode.C);
            jumpPressed   = Input.GetKeyDown(KeyCode.Space);
        }
        else crouchHeld = false;

        if (jumpPressed) jumpBufferTimer = jumpBuffer;

        // ---- grounded ---------------------------------------------------
        bool grounded = controller.isGrounded;
        if (grounded) coyoteTimer = coyoteTime;

        // ---- start slide ------------------------------------------------
        if (slidePressed && grounded && !sliding && slideCooldownTimer <= 0f
            && horizontalVelocity.magnitude >= slideMinSpeed)
        {
            StartSlide();
        }

        // ---- crouch (slide forces crouch height) ------------------------
        bool wantCrouch = crouchHeld || sliding;
        if (!wantCrouch && controller.height < standHeight - 0.05f && HasCeiling())
            wantCrouch = true;   // blocked overhead -> stay crouched
        IsCrouching = wantCrouch;

        float targetHeight = IsCrouching ? crouchHeight : standHeight;
        float newHeight = Mathf.Lerp(controller.height, targetHeight, crouchLerpSpeed * Time.deltaTime);
        if (Mathf.Abs(newHeight - targetHeight) < 0.01f) newHeight = targetHeight;
        controller.height = newHeight;
        controller.center = new Vector3(0f, newHeight * 0.5f, 0f);

        CurrentEyeHeight = Mathf.Lerp(CurrentEyeHeight,
            IsCrouching ? crouchEye : standEye, crouchLerpSpeed * Time.deltaTime);

        // ---- build wish direction (camera relative) ---------------------
        Vector3 wishDir = Vector3.zero;
        if (cameraTransform != null)
        {
            Vector3 fwd   = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right,   Vector3.up).normalized;
            wishDir = fwd * moveInput.y + right * moveInput.x;
            if (wishDir.sqrMagnitude > 1f) wishDir.Normalize();
        }

        // ---- horizontal movement ----------------------------------------
        if (sliding)
        {
            slideTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(slideTimer / slideDuration);
            horizontalVelocity = slideDirection * Mathf.Lerp(slideEndSpeed, slideSpeed, t);
            if (slideTimer <= 0f || !grounded) EndSlide();
        }
        else
        {
            float targetSpeed = 0f;
            if (wishDir.sqrMagnitude > 0.0001f)
            {
                if (IsCrouching)      targetSpeed = crouchSpeed;
                else if (walkModifier) targetSpeed = walkSpeed;
                else                   targetSpeed = runSpeed;

                if (weapons != null && weapons.IsAiming && !IsCrouching)
                    targetSpeed *= aimSpeedMultiplier;
            }

            float accel = grounded ? acceleration : airAcceleration;
            if (grounded || wishDir.sqrMagnitude > 0.0001f)
                horizontalVelocity = Vector3.MoveTowards(
                    horizontalVelocity, wishDir * targetSpeed, accel * Time.deltaTime);
        }

        // ---- jump --------------------------------------------------------
        bool canJump = grounded || coyoteTimer > 0f;
        if (jumpBufferTimer > 0f && canJump)
        {
            if (sliding) EndSlide();
            verticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(gravity) * jumpHeight);
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            if (animator != null) animator.SetTrigger("Jump");
        }

        // ---- gravity -----------------------------------------------------
        verticalVelocity += gravity * Time.deltaTime;
        if (grounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (verticalVelocity < -50f) verticalVelocity = -50f;

        // ---- move --------------------------------------------------------
        controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);

        // ---- rotation ----------------------------------------------------
        if (weapons != null && weapons.HasWeapon && !weapons.CurrentWeaponInstance.def.isMelee && cameraTransform != null)
        {
            // If holding a gun, force the ENTIRE player to face the camera direction
            Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Quaternion targetRot = Quaternion.LookRotation(camForward, Vector3.up) * Quaternion.Euler(0, 180f, 0); // The 180 flip we added earlier
            
            // Notice we use 'transform.rotation' instead of 't.rotation' so it moves the body AND the gun
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }
        else if (rotateToMoveDirection)
        {
            // If unarmed or melee, rotate towards movement direction
            Vector3 faceDir = horizontalVelocity;
            if (faceDir.sqrMagnitude > 0.25f)
            {
                Quaternion targetRot = Quaternion.LookRotation(faceDir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }
        }

        UpdateAnimator();
    }

    // ------------------------------------------------------------------
    void StartSlide()
    {
        sliding = true;
        slideTimer = slideDuration;
        slideCooldownTimer = slideCooldown + slideDuration;
        slideDirection = horizontalVelocity.sqrMagnitude > 0.1f
            ? horizontalVelocity.normalized : transform.forward;
    }

    void EndSlide()
    {
        sliding = false;
        slideTimer = 0f;
    }

    bool HasCeiling()
    {
        Vector3 origin = transform.position + Vector3.up * controller.radius;
        float dist = standHeight - controller.radius;
        return Physics.SphereCast(origin, controller.radius * 0.9f, Vector3.up,
            out _, dist, ceilingMask, QueryTriggerInteraction.Ignore);
    }

    void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", horizontalVelocity.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool("Grounded",  controller.isGrounded);
        animator.SetBool("Crouching", IsCrouching);
        animator.SetBool("Sliding",   sliding);
        animator.SetBool("Aiming",    weapons != null && weapons.IsAiming);
    }
}