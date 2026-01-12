


using System;
using System.Collections;
using UnityEngine;

[System.Serializable]
public class CameraPreset
{
    public string presetName = "Preset";
    public KeyCode hotkey = KeyCode.None;
    
    [Header("Target - Drag GameObject Here")]
    public Transform targetTransform; // DRAG GAMEOBJECT HERE
    
    [Header("Target Position (Auto-filled)")]
    [SerializeField, HideInInspector] public Vector3 _fallbackPosition = Vector3.zero;
    
    [Header("Camera Settings")]
    public float distance = 10f;
    public float horizontalAngle = 0f;
    public float verticalAngle = 30f;
    
    [Header("Transition")]
    public bool useSmoothTransition = true;
    public float transitionDuration = 1f;
    
    [Header("Visual")]
    public Color gizmoColor = Color.cyan;
    public float gizmoSize = 0.5f;
    
    // Property that auto-converts Transform to Vector3
    public Vector3 targetPosition
    {
        get
        {
            // Always use Transform position if available (live updating)
            if (targetTransform != null)
                return targetTransform.position;
            
            // Fallback to stored Vector3
            return _fallbackPosition;
        }
        set
        {
            // When setting position, clear transform reference
            // (means we want a static position, not following a GameObject)
            // targetTransform = null;
            _fallbackPosition = value;
        }
    }
    
      public Vector3 GetTargetPosition()
    {
        if (targetTransform != null)
            return targetTransform.position;
        return _fallbackPosition;
    }
    
    // Check if using Transform (live) vs static Vector3
    public bool IsUsingTransform => targetTransform != null;
    
    // Get the target GameObject name (for display)
    public string TargetName
    {
        get
        {
            if (targetTransform != null)
                return targetTransform.name;
            return "Static Position";
        }
    }
}

public class CameraOrbitAroundPoint : MonoBehaviour
{
    [Header("Orbit Settings")]
    public Transform orbitCenter;
    public float orbitDistance = 10f;
    public float orbitSpeed = 30f;
    
    [Header("Orbit Control")]
    public bool orbitEnabled = true;
    public bool lockOrbitPosition = false;
    
    public bool reverseOrbitDirection = false; 
    
    [Header("Mouse Controls")]
    public bool enableMouseControl = true;
    public float mouseSensitivity = 100f;
    
    [Header("View Angles")]
    public float currentHorizontalAngle = 0f;
    public float currentVerticalAngle = 30f;
    public float maxVerticalAngle = 80f;
    public float minVerticalAngle = -10f;
    
    [Header("Keyboard Movement - Orbit Center")]
    public bool enableKeyboardMovement = true;
    public KeyCode moveForwardKey = KeyCode.W;
    public KeyCode moveBackKey = KeyCode.S;
    public KeyCode moveLeftKey = KeyCode.A;
    public KeyCode moveRightKey = KeyCode.D;
    public KeyCode moveUpKey = KeyCode.E;
    public KeyCode moveDownKey = KeyCode.Q;
    public float moveSpeed = 5f;
    
    [Header("Preset Positions - Drag GameObjects")]
    public bool enablePresets = true;
    public bool showPresetGizmos = true;
    public bool updatePresetsInRealTime = true; // Auto-update if Transform moves
    
    [Space(10)]
    public CameraPreset[] presets = new CameraPreset[3]
    {
        new CameraPreset() 
        { 
            presetName = "Player View", 
            hotkey = KeyCode.Alpha1,
            // In Inspector: Drag Player GameObject here
            targetTransform = null, // Will be set in Inspector
            _fallbackPosition = new Vector3(0, 1, 0),
            distance = 10f,
            horizontalAngle = 0f,
            verticalAngle = 30f,
            gizmoColor = Color.cyan 
        },
        new CameraPreset() 
        { 
            presetName = "Enemy Base", 
            hotkey = KeyCode.Alpha2,
            // In Inspector: Drag Enemy Base GameObject here
            targetTransform = null,
            _fallbackPosition = new Vector3(5, 2, 5),
            distance = 15f,
            horizontalAngle = 90f,
            verticalAngle = 25f,
            gizmoColor = Color.green 
        },
        new CameraPreset() 
        { 
            presetName = "Treasure Chest", 
            hotkey = KeyCode.Alpha3,
            // In Inspector: Drag Chest GameObject here
            targetTransform = null,
            _fallbackPosition = new Vector3(-5, 3, -5),
            distance = 8f,
            horizontalAngle = 45f,
            verticalAngle = 70f,
            gizmoColor = Color.yellow 
        }
    };
    
    [Header("Quick Save/Load")]
    public KeyCode savePositionKey = KeyCode.F5;
    public KeyCode loadPositionKey = KeyCode.F9;
    public Transform quickSaveTransform; // Drag any GameObject to save as quick save
    
    [Header("Orbit Control Keys")]
    public KeyCode toggleOrbitKey = KeyCode.O;
    public KeyCode lockOrbitKey = KeyCode.L;
    public KeyCode freezeCameraKey = KeyCode.F;
    public KeyCode resetKey = KeyCode.R;
    
    [Header("Smooth Movement")]
    public float smoothMoveDuration = 1f;
    
    private Vector3 offset;
    private bool isMovingSmoothly = false;
    private bool cameraFrozen = false;
    private Vector3 frozenCameraPosition;
    private Quaternion frozenCameraRotation;
    private Vector3 originalPosition;
    
    void Start()
    {
        // Create orbit center if not assigned
        if (orbitCenter == null)
        {
            GameObject centerObject = new GameObject("OrbitCenter");
            orbitCenter = centerObject.transform;
            // orbitCenter.position = Vector3.zero;
            orbitCenter.position = presets[0].targetPosition;
            orbitDistance = presets[0].distance;
            currentVerticalAngle = presets[0].verticalAngle;
            currentHorizontalAngle = presets[0].horizontalAngle;
            Debug.Log("Created orbit center at world zero");
        }
        
        // Initialize camera position
        UpdateCameraPosition();
        
        // Store the initial offset
        offset = transform.position - orbitCenter.position;
        
        originalPosition = transform.position;
        
        PrintControls();
    }
    
    void PrintControls()
    {
        Debug.Log("=== CAMERA CONTROLS ===");
        Debug.Log("Right-click + drag: Manual orbit");
        Debug.Log("Arrow Keys: Manual orbit (keyboard)");
        Debug.Log("O: Toggle orbiting");
        Debug.Log("L: Lock/unlock orbit position");
        Debug.Log("F: Freeze/unfreeze camera");
        Debug.Log("WASD/QE: Move orbit center");
        Debug.Log("R: Reset to default view");
        Debug.Log("F5: Save current target");
        Debug.Log("F9: Load saved target");
        
        if (enablePresets)
        {
            Debug.Log("=== PRESET HOTKEYS ===");
            foreach (var preset in presets)
            {
                if (preset.hotkey != KeyCode.None)
                {
                    string targetInfo = preset.IsUsingTransform ? 
                        $"Following: {preset.targetTransform.name}" : 
                        $"Static: {preset.targetPosition}";
                    
                    Debug.Log($"{preset.hotkey}: {preset.presetName} - {targetInfo}");
                }
            }
        }
    }
    
    void Update()
    {
        HandleControlKeys();
        
        if (!cameraFrozen)
        {
            HandleInput();
            
            if (orbitEnabled && !lockOrbitPosition)
            {
                UpdateOrbitAngles();
            }
            
            if (enableKeyboardMovement)
            {
                HandleKeyboardMovement();
            }
            
            if (enablePresets)
            {
                HandlePresetPositions();
                HandleQuickSaveLoad();
            }
            
            UpdateCameraPosition();
        }
    }
    
    void HandleControlKeys()
    {
        // Toggle orbiting on/off
        if (Input.GetKeyDown(toggleOrbitKey))
        {
            ToggleOrbit();
        }
        
        // Lock/unlock orbit position
        if (Input.GetKeyDown(lockOrbitKey))
        {
            ToggleOrbitLock();
        }
        
        // Freeze/unfreeze camera completely
        if (Input.GetKeyDown(freezeCameraKey))
        {
            ToggleCameraFreeze();
        }
        
        // Reset to default view
        if (Input.GetKeyDown(resetKey))
        {
            ResetToDefault();
        }
    }
    
      // Orbit control methods
    public void ToggleOrbit()
    {
        orbitEnabled = !orbitEnabled;
        Debug.Log($"Orbiting {(orbitEnabled ? "ENABLED" : "DISABLED")}");
    }
    
    public void ToggleOrbitLock()
    {
        lockOrbitPosition = !lockOrbitPosition;
        Debug.Log($"Orbit position {(lockOrbitPosition ? "LOCKED" : "UNLOCKED")}");
        
        // If unlocking, reset auto-rotation angle to current
        if (!lockOrbitPosition)
        {
            currentHorizontalAngle = transform.eulerAngles.y;
            currentVerticalAngle = transform.eulerAngles.x;
        }
    }
    
    public void ToggleCameraFreeze()
    {
        cameraFrozen = !cameraFrozen;
        
        if (cameraFrozen)
        {
            frozenCameraPosition = transform.position;
            frozenCameraRotation = transform.rotation;
            Debug.Log("Camera FROZEN");
        }
        else
        {
            Debug.Log("Camera UNFROZEN");
        }
    }
    
    void HandleInput()
    {
        if (!enableMouseControl) return;
        
        // Mouse right click and drag
        if (Input.GetMouseButton(1)) // Right mouse button
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
            
            // Horizontal rotation
            currentHorizontalAngle += mouseX;
            
            // Vertical rotation with limits
            currentVerticalAngle -= mouseY;
            currentVerticalAngle = Mathf.Clamp(currentVerticalAngle, minVerticalAngle, maxVerticalAngle);
        }
        
        // Keyboard orbit controls
        if (Input.GetKey(KeyCode.LeftArrow))
            currentHorizontalAngle -= orbitSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow))
            currentHorizontalAngle += orbitSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow))
            currentVerticalAngle = Mathf.Clamp(currentVerticalAngle + orbitSpeed * Time.deltaTime, minVerticalAngle, maxVerticalAngle);
        if (Input.GetKey(KeyCode.DownArrow))
            currentVerticalAngle = Mathf.Clamp(currentVerticalAngle - orbitSpeed * Time.deltaTime, minVerticalAngle, maxVerticalAngle);
    }
    
    void UpdateOrbitAngles()
    {
        // Auto-rotate if no manual input
        if (!Input.GetMouseButton(1) && !Input.anyKey)
        {
            float currentSpeed = reverseOrbitDirection ? -orbitSpeed : orbitSpeed;
            // currentHorizontalAngle += orbitSpeed * Time.deltaTime;
            currentHorizontalAngle += currentSpeed * Time.deltaTime;
        }
    }
    
    void HandleKeyboardMovement()
    {
        if (isMovingSmoothly || cameraFrozen) return;
        
        Vector3 moveDirection = Vector3.zero;
        
        // Forward/Backward (Z-axis)
        if (Input.GetKey(moveForwardKey))
            moveDirection.z += 1;
        if (Input.GetKey(moveBackKey))
            moveDirection.z -= 1;
            
        // Left/Right (X-axis)
        if (Input.GetKey(moveLeftKey))
            moveDirection.x -= 1;
        if (Input.GetKey(moveRightKey))
            moveDirection.x += 1;
            
        // Up/Down (Y-axis)
        if (Input.GetKey(moveUpKey))
            moveDirection.y += 1;
        if (Input.GetKey(moveDownKey))
            moveDirection.y -= 1;
            
        // Apply movement
        if (moveDirection != Vector3.zero)
        {
            moveDirection.Normalize();
            orbitCenter.position += moveDirection * moveSpeed * Time.deltaTime;
        }
    }
    
    void HandlePresetPositions()
    {
        if (isMovingSmoothly || cameraFrozen) return;
        
        foreach (var preset in presets)
        {
            if (preset.hotkey != KeyCode.None && Input.GetKeyDown(preset.hotkey))
            {
                LoadPreset(preset);
            }
        }
    }
    
    void HandleQuickSaveLoad()
    {
        if (Input.GetKeyDown(savePositionKey))
        {
            SaveCurrentToQuickSave();
            Debug.Log($"Quick save created: Target={quickSaveTransform?.name ?? "None"}");
        }
        
        if (Input.GetKeyDown(loadPositionKey) && quickSaveTransform != null)
        {
            MoveToTransform(quickSaveTransform, smoothMoveDuration);
            Debug.Log($"Loaded quick save: {quickSaveTransform.name}");
        }
    }
    
    // ========== TRANSFORM-BASED PRESET METHODS ==========
    
    public void LoadPreset(CameraPreset preset)
    {
        if (preset.targetTransform == null && preset.targetPosition == Vector3.zero)
        {
            Debug.LogWarning($"Preset '{preset.presetName}' has no target!");
            return;
        }
        
        string targetInfo = preset.IsUsingTransform ? 
            $"Following {preset.targetTransform.name}" : 
            $"Static position {preset.targetPosition}";
        
        Debug.Log($"Loading preset: {preset.presetName} - {targetInfo}");
        
        if (preset.useSmoothTransition)
        {
            StartCoroutine(TransitionToPresetCoroutine(preset));
        }
        else
        {
            ApplyPresetImmediately(preset);
        }
    }
    
    IEnumerator TransitionToPresetCoroutine(CameraPreset preset)
    {
        isMovingSmoothly = true;
        
        Vector3 startTargetPos = orbitCenter.position;
        float startDistance = orbitDistance;
        float startHorizontal = currentHorizontalAngle;
        float startVertical = currentVerticalAngle;
        
        float elapsed = 0f;
        float duration = preset.transitionDuration > 0 ? preset.transitionDuration : smoothMoveDuration;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            
            // If preset uses Transform, get live position each frame
            // Vector3 targetPos = preset.IsUsingTransform ? 
            //     preset.targetTransform.position : 
            //     preset.targetPosition;
            Vector3 targetPos = preset.GetTargetPosition();
            
            // Smooth interpolation
            orbitCenter.position = Vector3.Lerp(startTargetPos, targetPos, t);
            orbitDistance = Mathf.Lerp(startDistance, preset.distance, t);
            // currentHorizontalAngle = Mathf.LerpAngle(startHorizontal, preset.horizontalAngle, t);
            currentVerticalAngle = Mathf.Lerp(startVertical, preset.verticalAngle, t);
            
            UpdateCameraPosition();
            yield return null;
        }
        
        ApplyPresetImmediately(preset);
        isMovingSmoothly = false;
    }
    
    void ApplyPresetImmediately(CameraPreset preset)
    {
        // Auto-converts Transform to Vector3 via the property
        // orbitCenter.position = preset.targetPosition;
        orbitCenter.position = preset.GetTargetPosition();
        orbitDistance = preset.distance;
        // currentHorizontalAngle = preset.horizontalAngle;
        // currentHorizontalAngle = currentHorizontalAngle;
        currentVerticalAngle = preset.verticalAngle;
        
        UpdateCameraPosition();
    }
    
    // ========== TRANSFORM UTILITY METHODS ==========
    
    public void MoveToTransform(Transform targetTransform, float duration = 1f)
    {
        if (targetTransform == null) return;
        
        StartCoroutine(MoveToTransformCoroutine(targetTransform, duration));
    }
    
    IEnumerator MoveToTransformCoroutine(Transform targetTransform, float duration)
    {
        isMovingSmoothly = true;
        Vector3 startPos = orbitCenter.position;
        float elapsed = 0f;
        
        Debug.Log($"Moving to follow: {targetTransform.name}");
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            
            // Follow the Transform in real-time during movement
            orbitCenter.position = Vector3.Lerp(startPos, targetTransform.position, t);
            
            UpdateCameraPosition();
            yield return null;
        }
        
        // Continue following the Transform
        orbitCenter.position = targetTransform.position;
        UpdateCameraPosition();
        isMovingSmoothly = false;
    }
    
    public void FollowTransform(Transform targetTransform)
    {
        orbitCenter.position = targetTransform.position;
        UpdateCameraPosition();
        Debug.Log($"Now following: {targetTransform.name}");
    }
    
    public void SaveCurrentToQuickSave()
    {
        quickSaveTransform = orbitCenter;
        Debug.Log($"Quick save set to current orbit center");
    }
    
    void ResetToDefault()
    {
        currentHorizontalAngle = 0f;
        currentVerticalAngle = 30f;
        orbitDistance = 10f;
        orbitEnabled = true;
        lockOrbitPosition = false;
        
        if (orbitCenter != null)
        {
            orbitCenter.position = Vector3.zero;
        }
        
        UpdateCameraPosition();
        Debug.Log("Reset to default view");
    }
    
    void UpdateCameraPosition()
    {
        if (orbitCenter == null || cameraFrozen) return;
        
        // Calculate camera position
        Quaternion verticalRotation = Quaternion.Euler(currentVerticalAngle, 0, 0);
        Quaternion horizontalRotation = Quaternion.Euler(0, currentHorizontalAngle, 0);
        Quaternion finalRotation = horizontalRotation * verticalRotation;
        
        Vector3 orbitPosition = orbitCenter.position + (finalRotation * Vector3.forward * -orbitDistance);
        
        // Set camera position and look at center
        transform.position = orbitPosition;
        transform.LookAt(orbitCenter.position);
    }
    
    // Public API methods
    public void UpdateOrbitCenter(Transform newTransform)
    {
        if (newTransform != null && !isMovingSmoothly && !cameraFrozen)
        {
            orbitCenter.position = newTransform.position;
            UpdateCameraPosition();
        }
    }
    
    public void UpdateOrbitCenter(Vector3 newPosition)
    {
        if (orbitCenter != null && !isMovingSmoothly && !cameraFrozen)
        {
            orbitCenter.position = newPosition;
            UpdateCameraPosition();
        }
    }
    
    // Draw gizmos showing Transform connections
    void OnDrawGizmosSelected()
    {
        if (orbitCenter != null)
        {
            // Draw orbit center
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(orbitCenter.position, 0.5f);
            
            // Draw orbit path
            Gizmos.color = orbitEnabled ? Color.green : Color.gray;
            Gizmos.DrawWireSphere(orbitCenter.position, orbitDistance);
            
            // Draw line from center to camera
            Gizmos.color = lockOrbitPosition ? Color.red : Color.blue;
            Gizmos.DrawLine(orbitCenter.position, transform.position);
            
            if (showPresetGizmos && presets != null)
            {
                foreach (var preset in presets)
                {
                    if (preset.targetPosition != Vector3.zero)
                    {
                        Gizmos.color = preset.gizmoColor;
                        Gizmos.DrawWireSphere(preset.targetPosition, preset.gizmoSize);
                        
                        // Draw line from camera to preset if Transform exists
                        if (preset.targetTransform != null)
                        {
                            Gizmos.color = Color.white;
                            Gizmos.DrawLine(transform.position, preset.targetPosition);
                            
                            // Draw icon for Transform-based presets
                            Gizmos.DrawIcon(preset.targetPosition + Vector3.up * 0.3f, 
                                preset.IsUsingTransform ? "d_Linked" : "d_PreMatCube", true);
                        }
                    }
                }
            }
        }
    }
}