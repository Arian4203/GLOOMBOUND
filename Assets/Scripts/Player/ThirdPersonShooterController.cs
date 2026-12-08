using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// GLOOMBOUND third-person controller.
/// Attach to the Player root (with CharacterController). Assign a camera pivot,
/// or let the script create one. Uses WASD, mouse, Space, Shift, Ctrl and LMB.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ThirdPersonShooterController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] Transform cameraPivot;
    [SerializeField] float cameraDistance = 4.5f;
    [SerializeField] float cameraHeight = 1.6f;
    [SerializeField] float mouseSensitivity = 0.12f;
    [SerializeField] float minPitch = -30f;
    [SerializeField] float maxPitch = 65f;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 4.5f;
    [SerializeField] float sprintSpeed = 7f;
    [SerializeField] float jumpHeight = 1.25f;
    [SerializeField] float gravity = -22f;
    [SerializeField] float dodgeSpeed = 11f;
    [SerializeField] float dodgeDuration = 0.22f;
    [SerializeField] float turnSharpness = 14f;

    [Header("Combat")]
    [SerializeField] Camera gameplayCamera;
    [SerializeField] int shotDamage = 1;
    [SerializeField] float shotRange = 100f;
    [SerializeField] float shotsPerSecond = 5f;
    [SerializeField] LayerMask shotMask = ~0;
    [SerializeField] Animator animator;

    CharacterController controller;
    float yaw;
    float pitch = 12f;
    float verticalVelocity;
    float dodgeTimer;
    float nextShotTime;
    Vector3 dodgeDirection;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (!GetComponent<SkeletonVisual>()) gameObject.AddComponent<SkeletonVisual>();
        if (!gameplayCamera) gameplayCamera = Camera.main;
        if (!cameraPivot)
        {
            var pivot = new GameObject("ThirdPersonCameraPivot");
            cameraPivot = pivot.transform;
        }
        yaw = transform.eulerAngles.y;
        LockCursor(true);
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null) return;
        Look();
        Move();
        Shoot();
        if (Keyboard.current.escapeKey.wasPressedThisFrame) LockCursor(false);
        if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            LockCursor(true);
    }

    void LateUpdate()
    {
        if (!gameplayCamera || !cameraPivot) return;
        Vector3 focus = transform.position + Vector3.up * cameraHeight;
        cameraPivot.position = focus;
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desired = focus - cameraPivot.forward * cameraDistance;
        gameplayCamera.transform.position = desired;
        gameplayCamera.transform.rotation = cameraPivot.rotation;
    }

    void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;
        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;
        yaw += delta.x;
        pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);
    }

    void Move()
    {
        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity < 0f) verticalVelocity = -2f;

        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 forward = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
        Vector3 right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
        Vector3 move = forward * input.y + right * input.x;

        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame && dodgeTimer <= 0f && move.sqrMagnitude > 0.05f)
        {
            dodgeDirection = move.normalized;
            dodgeTimer = dodgeDuration;
        }

        if (dodgeTimer > 0f)
        {
            dodgeTimer -= Time.deltaTime;
            move = dodgeDirection * dodgeSpeed;
        }
        else
        {
            float speed = (Keyboard.current.leftShiftKey.isPressed ? sprintSpeed : moveSpeed);
            move *= speed;
            if (move.sqrMagnitude > 0.05f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(move.x, 0, move.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSharpness * Time.deltaTime);
            }
        }

        if (grounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        if (animator)
        {
            animator.SetFloat("Speed", input.magnitude * (Keyboard.current.leftShiftKey.isPressed ? 1.5f : 1f));
            animator.SetBool("Grounded", grounded);
        }
    }

    void Shoot()
    {
        if (Cursor.lockState != CursorLockMode.Locked || !Mouse.current.leftButton.isPressed) return;
        if (Time.time < nextShotTime || !gameplayCamera) return;
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);

        Ray ray = gameplayCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, shotRange, shotMask, QueryTriggerInteraction.Ignore))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy) enemy.TakeDamage(shotDamage);
        }
    }

    public static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
