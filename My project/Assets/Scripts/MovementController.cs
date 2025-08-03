using System.Collections;
using UnityEngine;

/// <summary>
/// Simple and clean movement controller for dog rotation
/// Handles smooth rotation of the dog model
/// </summary>
public class MovementController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 360f; // Increased from 180f for faster rotation
    [SerializeField] private Transform dogModel; // The actual visual dog model to rotate
    
    [Header("Debug")]
    [SerializeField] private bool showDebug = false;
    
    private bool isRotating = false;
    
    void Start()
    {
        // Auto-find the dog model if not assigned
        if (dogModel == null)
        {
            dogModel = FindDogVisualModel();
        }
        
        if (dogModel == null)
        {
            dogModel = transform; // Fallback to this transform
        }
        
        if (showDebug)
        {
            Debug.Log($"MovementController: Using model '{dogModel.name}' for rotation");
        }
    }
    
    /// <summary>
    /// Rotate the dog by a specific angle (positive = right, negative = left)
    /// </summary>
    public void RotateDog(float degrees)
    {
        if (isRotating)
        {
            if (showDebug) Debug.Log("MovementController: Already rotating, ignoring new rotation");
            return;
        }
        
        StartCoroutine(RotateCoroutine(degrees));
    }
    
    /// <summary>
    /// Quick rotation shortcuts
    /// </summary>
    public void TurnLeft() => RotateDog(-90f);
    public void TurnRight() => RotateDog(90f);
    public void TurnAround() => RotateDog(180f);
    
    /// <summary>
    /// The actual rotation coroutine - smooth rotation over time
    /// </summary>
    private IEnumerator RotateCoroutine(float targetDegrees)
    {
        isRotating = true;
        
        if (showDebug)
        {
            Debug.Log($"MovementController: Rotating {targetDegrees}° at {rotationSpeed}°/s");
        }
        
        float rotatedAmount = 0f;
        float rotationDirection = Mathf.Sign(targetDegrees);
        float absTargetDegrees = Mathf.Abs(targetDegrees);
        
        while (rotatedAmount < absTargetDegrees)
        {
            float rotationThisFrame = rotationSpeed * Time.deltaTime;
            
            // Don't overshoot the target
            if (rotatedAmount + rotationThisFrame > absTargetDegrees)
            {
                rotationThisFrame = absTargetDegrees - rotatedAmount;
            }
            
            // Apply the rotation
            dogModel.Rotate(0, rotationDirection * rotationThisFrame, 0, Space.World);
            rotatedAmount += rotationThisFrame;
            
            yield return null;
        }
        
        if (showDebug)
        {
            Debug.Log($"MovementController: Rotation complete. Final Y: {dogModel.eulerAngles.y:F1}°");
        }
        
        isRotating = false;
    }
    
    /// <summary>
    /// Find the visual dog model (child with renderer)
    /// </summary>
    private Transform FindDogVisualModel()
    {
        // Look for child with SkinnedMeshRenderer (animated models)
        SkinnedMeshRenderer skinnedRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        if (skinnedRenderer != null)
        {
            return skinnedRenderer.transform;
        }
        
        // Look for child with MeshRenderer (static models)
        MeshRenderer meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (meshRenderer != null)
        {
            return meshRenderer.transform;
        }
        
        return null;
    }
    
    /// <summary>
    /// Get current rotation status
    /// </summary>
    public bool IsRotating => isRotating;
    public float CurrentYRotation => dogModel.eulerAngles.y;
} 