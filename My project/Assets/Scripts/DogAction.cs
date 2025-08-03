using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Defines the four core states the dog can be in
/// </summary>
public enum DogState
{
    Sit,
    Stand, 
    Lie,
    Walk
}

/// <summary>
/// Defines how an action should be executed
/// </summary>
public enum ActionExecutionType
{
    Animation,    // Plays animation clip
    Vector,       // Uses transform manipulation
    State         // Changes state only
}

/// <summary>
/// Defines a complete action that the dog can perform
/// </summary>
[System.Serializable]
public class DogAction
{
    [Header("Basic Properties")]
    public string actionName;
    public DogState requiredState;
    public ActionExecutionType executionType;
    public float duration;
    
    [Header("Animation Settings")]
    public string animationName;
    
    [Header("Vector Movement Settings")]
    public float rotationAmount;
    public Vector3 movementDirection;
    public float movementDistance;
    
    [Header("Special Behaviors")]
    public bool resetToCenter; // For actions like Sit that need to face camera
    
    /// <summary>
    /// Constructor for Animation actions
    /// </summary>
    public static DogAction CreateAnimationAction(string name, DogState requiredState, string animationName, float duration, bool resetToCenter = false)
    {
        return new DogAction
        {
            actionName = name,
            requiredState = requiredState,
            executionType = ActionExecutionType.Animation,
            animationName = animationName,
            duration = duration,
            resetToCenter = resetToCenter
        };
    }
    
    /// <summary>
    /// Constructor for Vector actions
    /// </summary>
    public static DogAction CreateVectorAction(string name, float rotationAmount, float duration)
    {
        return new DogAction
        {
            actionName = name,
            requiredState = DogState.Stand, // Allow rotation from any state, default to Stand
            executionType = ActionExecutionType.Vector,
            rotationAmount = rotationAmount,
            duration = duration
        };
    }
    
    /// <summary>
    /// Constructor for State actions
    /// </summary>
    public static DogAction CreateStateAction(string name, DogState requiredState)
    {
        return new DogAction
        {
            actionName = name,
            requiredState = requiredState,
            executionType = ActionExecutionType.State,
            duration = 0f
        };
    }
} 