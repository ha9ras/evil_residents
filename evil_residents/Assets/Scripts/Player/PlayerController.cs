using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First Person Player Controller
/// Handles WASD movement, mouse look, and flashlight toggling.
/// Uses New Input System (Keyboard.current).
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3.0f;
    public float sprintSpeed = 6.0f;
    public float gravity = 9.8f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2.0f;
    public Transform cameraTransform;

    [Header("Flashlight")]
    public Light flashlight;
    public Key toggleKey = Key.F;

    private CharacterController controller;
    private float verticalVelocity = 0.0f;
    private float cameraPitch = 0.0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        // Lock and hide cursor for FPS controls
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Ensure we have a character controller
        if (controller == null)
        {
            controller = gameObject.AddComponent<CharacterController>();
        }
    }

    void Update()
    {
        // Disable controls if the game is paused (in a menu)
        if (Time.timeScale == 0f) return;

        HandleMouseLook();
        HandleMovement();
        HandleFlashlight();
    }

    private void HandleMouseLook()
    {
        if (cameraTransform == null || Mouse.current == null) return;

        // Mouse inputs delta
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * mouseSensitivity * 0.1f; // scaling for new input system
        float mouseY = mouseDelta.y * mouseSensitivity * 0.1f;

        // Rotate player horizontally
        transform.Rotate(Vector3.up * mouseX);

        // Rotate camera vertically
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);
        cameraTransform.localEulerAngles = Vector3.right * cameraPitch;
    }

    private void HandleMovement()
    {
        if (controller == null || Keyboard.current == null) return;

        // Keyboard inputs
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.wKey.isPressed) moveZ += 1f;
        if (Keyboard.current.sKey.isPressed) moveZ -= 1f;
        if (Keyboard.current.dKey.isPressed) moveX += 1f;
        if (Keyboard.current.aKey.isPressed) moveX -= 1f;

        // Determine speed
        bool isSprinting = Keyboard.current.leftShiftKey.isPressed;
        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        // Calculate move direction relative to player facing
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        if (move.sqrMagnitude > 1f) move.Normalize(); // prevent diagonal speed boost
        move *= currentSpeed;

        // Apply gravity
        if (controller.isGrounded)
        {
            verticalVelocity = -gravity * 0.1f; // Keep grounded tightly
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        move.y = verticalVelocity;

        // Move controller
        controller.Move(move * Time.deltaTime);
    }

    private void HandleFlashlight()
    {
        if (Keyboard.current == null) return;

        // Toggle the spotlight on and off
        if (Keyboard.current[toggleKey].wasPressedThisFrame)
        {
            if (flashlight != null)
            {
                flashlight.enabled = !flashlight.enabled;
            }
        }
    }
}
