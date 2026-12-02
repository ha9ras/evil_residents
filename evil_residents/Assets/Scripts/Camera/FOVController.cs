using UnityEngine;

/// <summary>
/// Controls the camera's Field of View (FOV).
/// FOV = how "wide" the camera sees. Higher FOV = see more but things look stretched.
/// 
/// Usage: Attach this script to the Main Camera.
/// Other scripts can call SetTargetFOV() to change the FOV (e.g., aiming down sights).
/// </summary>
public class FOVController : MonoBehaviour
{
    [Header("FOV Settings")]
    [Tooltip("Minimum allowed FOV (zoomed in)")]
    [SerializeField] private float minFOV = 60f;

    [Tooltip("Maximum allowed FOV (zoomed out)")]
    [SerializeField] private float maxFOV = 120f;

    [Tooltip("Default FOV when the game starts")]
    [SerializeField] private float defaultFOV = 75f;

    [Tooltip("How fast the FOV transitions (higher = faster)")]
    [SerializeField] private float fovLerpSpeed = 5f;

    // Internal state
    private Camera cam;
    private float targetFOV;
    private float currentFOV;
    private float lastAspectRatio;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("FOVController: No Camera component found on this GameObject! Attach this script to a Camera.");
            enabled = false;
            return;
        }

        // Start at the default FOV
        targetFOV = defaultFOV;
        currentFOV = defaultFOV;
        lastAspectRatio = GetAspectRatio();

        // Apply the initial projection matrix
        UpdateProjectionMatrix();
    }

    private void Update()
    {
        // Smoothly interpolate toward the target FOV
        if (!Mathf.Approximately(currentFOV, targetFOV))
        {
            currentFOV = Mathf.Lerp(currentFOV, targetFOV, fovLerpSpeed * Time.deltaTime);

            // Snap if very close (avoid endless tiny movements)
            if (Mathf.Abs(currentFOV - targetFOV) < 0.01f)
            {
                currentFOV = targetFOV;
            }

            UpdateProjectionMatrix();
        }

        // Check if the window was resized (aspect ratio changed)
        float currentAspect = GetAspectRatio();
        if (!Mathf.Approximately(currentAspect, lastAspectRatio))
        {
            lastAspectRatio = currentAspect;
            UpdateProjectionMatrix();
        }
    }

    /// <summary>
    /// Set a new target FOV. The camera will smoothly transition to this value.
    /// Example: Call SetTargetFOV(45f) when aiming down sights.
    /// Example: Call SetTargetFOV(75f) to return to normal view.
    /// </summary>
    public void SetTargetFOV(float fov)
    {
        targetFOV = Mathf.Clamp(fov, minFOV, maxFOV);
    }

    /// <summary>
    /// Instantly set the FOV (no smooth transition).
    /// </summary>
    public void SetFOVImmediate(float fov)
    {
        targetFOV = Mathf.Clamp(fov, minFOV, maxFOV);
        currentFOV = targetFOV;
        UpdateProjectionMatrix();
    }

    /// <summary>
    /// Reset FOV back to default.
    /// </summary>
    public void ResetFOV()
    {
        SetTargetFOV(defaultFOV);
    }

    /// <summary>
    /// Get the current FOV value.
    /// </summary>
    public float GetCurrentFOV()
    {
        return currentFOV;
    }

    /// <summary>
    /// Computes and applies the projection matrix based on current FOV and aspect ratio.
    /// We set this manually (instead of just setting camera.fieldOfView) to demonstrate
    /// understanding of the projection matrix — a key computer graphics concept.
    /// </summary>
    private void UpdateProjectionMatrix()
    {
        float aspect = GetAspectRatio();

        // Matrix4x4.Perspective creates a perspective projection matrix
        // Parameters: vertical FOV (degrees), aspect ratio, near clip, far clip
        cam.projectionMatrix = Matrix4x4.Perspective(
            currentFOV,
            aspect,
            cam.nearClipPlane,
            cam.farClipPlane
        );
    }

    /// <summary>
    /// Returns the current screen aspect ratio (width / height).
    /// </summary>
    private float GetAspectRatio()
    {
        if (Screen.height == 0) return 1.78f; // fallback to 16:9
        return (float)Screen.width / Screen.height;
    }

    // Show the current FOV in the Scene view for debugging
    private void OnValidate()
    {
        if (cam != null)
        {
            targetFOV = Mathf.Clamp(defaultFOV, minFOV, maxFOV);
        }
    }
}
