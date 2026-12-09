
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDecay = 12f;

    [Header("Running Effects")]
    [SerializeField] private ParticleSystem runningDust;

    [Header("Jumping Effects")]
    [SerializeField] private ParticleSystem landingDust;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private bool wasGrounded = true;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private Vector3 knockbackVelocity;

    private float hitPauseTimer = 0f;

    public float CurrentSpeed { get; private set; }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (hitPauseTimer > 0f)
        {
            hitPauseTimer -= Time.deltaTime;
            return;
        }

        if (Keyboard.current == null) return;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;

        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.wKey.isPressed) z += 1f;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction =
            (forward * z + right * x).normalized;

        bool running =
            Keyboard.current.leftShiftKey.isPressed;

        CurrentSpeed = running ? runSpeed : walkSpeed;

        if (controller.isGrounded)
        {
            verticalVelocity.y = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                verticalVelocity.y =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);

                if (SFXManager.Instance != null)
                    SFXManager.Instance.PlayJump();
            }
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 movement =
            direction * CurrentSpeed + verticalVelocity;

        movement += knockbackVelocity;

        controller.Move(movement * Time.deltaTime);
        bool groundedNow = controller.isGrounded;

        // Actualizar animaciones
        if (animator != null)
        {
            float animationSpeed = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                animationSpeed = running ? 2f : 1f;
            }

            animator.SetFloat("Speed", animationSpeed);
            animator.SetBool("IsGrounded", groundedNow);
        }

        if (!wasGrounded && groundedNow && verticalVelocity.y < -1f)
        {
            if (SFXManager.Instance != null)
                SFXManager.Instance.PlayPlayerLanding();

            if (landingDust != null)
            {
                landingDust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                landingDust.Play();
            }
        }

        wasGrounded = groundedNow;
        UpdateRunningDust(running, direction);
        bool isRunningNow =
                        running &&
                        direction.sqrMagnitude > 0.01f &&
                        groundedNow;

        if (SFXManager.Instance != null)
            SFXManager.Instance.SetRunningSound(isRunningNow);

        knockbackVelocity = Vector3.MoveTowards(
            knockbackVelocity,
            Vector3.zero,
            knockbackDecay * Time.deltaTime
        );

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    public void ApplyKnockback(
        Vector3 direction,
        float horizontalForce,
        float upwardForce)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        knockbackVelocity =
            direction.normalized * horizontalForce;

        verticalVelocity.y = Mathf.Max(
            verticalVelocity.y,
            upwardForce
        );
    }

    public void ApplyHitPause(float duration)
    {
        hitPauseTimer = Mathf.Max(hitPauseTimer, duration);
    }
    private void UpdateRunningDust(bool running, Vector3 direction)
    {
        bool shouldPlay =
            running &&
            direction.sqrMagnitude > 0.01f &&
            controller.isGrounded &&
            hitPauseTimer <= 0f;

        if (runningDust == null)
            return;

        if (shouldPlay && !runningDust.isPlaying)
        {
            runningDust.Play();
        }
        else if (!shouldPlay && runningDust.isPlaying)
        {
            runningDust.Stop();
        }
    }
}
