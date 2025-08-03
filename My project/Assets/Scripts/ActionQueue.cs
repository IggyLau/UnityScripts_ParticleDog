using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Manages sequential execution of dog actions
/// Only contains user-requested actions, never transition actions
/// </summary>
public class ActionQueue : MonoBehaviour
{
    [Header("Queue Settings")]
    [SerializeField] private float actionDelay = 0.5f; // Delay between actions
    
    private Queue<DogAction> pendingActions = new Queue<DogAction>();
    private DogAction currentAction = null;
    private bool isExecutingAction = false;
    private bool isProcessingQueue = false;
    
    // Components - will be assigned by DogStateManager
    private AnimationController animationController;
    private MovementController movementController;
    private System.Action onActionCompleteCallback;
    
    /// <summary>
    /// Initialize the queue with required components
    /// </summary>
    public void Initialize(AnimationController animController, MovementController moveController, System.Action onCompleteCallback)
    {
        animationController = animController;
        movementController = moveController;
        onActionCompleteCallback = onCompleteCallback;
    }
    
    /// <summary>
    /// Add a single action to the queue
    /// </summary>
    public void EnqueueAction(DogAction action)
    {
        if (action == null)
        {
            Debug.LogWarning("ActionQueue: Attempted to enqueue null action");
            return;
        }
        
        Debug.Log($"🔥 ActionQueue: ENQUEUING ACTION '{action.actionName}' (Type: {action.executionType})");
        
        // Special debugging for rotation
        if (action.actionName == "TurnLeft" || action.actionName == "TurnRight")
        {
            Debug.Log($"🔄 ROTATION ACTION ENQUEUED: {action.actionName}");
            Debug.Log($"   - Rotation Amount: {action.rotationAmount}°");
            Debug.Log($"   - Duration: {action.duration}s");
            Debug.Log($"   - MovementController assigned: {(movementController != null ? "YES" : "NO")}");
        }
        
        pendingActions.Enqueue(action);
        
        Debug.Log($"📋 ActionQueue: Queue size is now {pendingActions.Count}");
        
        if (!isProcessingQueue)
        {
            Debug.Log($"🚀 ActionQueue: Starting queue processing...");
            StartCoroutine(ProcessQueue());
        }
        else
        {
            Debug.Log($"⏳ ActionQueue: Already processing, action will be queued");
        }
    }
    
    /// <summary>
    /// Add multiple actions to the queue (for batch sequences)
    /// </summary>
    public void EnqueueSequence(List<DogAction> actions)
    {
        if (actions == null || actions.Count == 0) return;
        
        foreach (var action in actions)
        {
            if (action != null)
            {
                pendingActions.Enqueue(action);
            }
        }
        
        // Start processing if not already running
        if (!isProcessingQueue)
        {
            StartCoroutine(ProcessQueue());
        }
    }
    
    /// <summary>
    /// Clear all pending actions (used when entering interrupt/fist mode)
    /// </summary>
    public void ClearQueue()
    {
        pendingActions.Clear();
        
        // Stop current action if executing
        if (isExecutingAction)
        {
            StopAllCoroutines();
            isExecutingAction = false;
            isProcessingQueue = false;
            currentAction = null;
            
            // Stop animation and movement controllers
            if (animationController != null)
                animationController.StopCurrentAction();
            // MovementController stops automatically when coroutines are stopped
        }
    }
    
    /// <summary>
    /// Main queue processing coroutine
    /// </summary>
    private IEnumerator ProcessQueue()
    {
        isProcessingQueue = true;
        
        while (pendingActions.Count > 0)
        {
            currentAction = pendingActions.Dequeue();
            
            // Execute the action
            yield return StartCoroutine(ExecuteAction(currentAction));
            
            // Small delay between actions
            if (pendingActions.Count > 0)
            {
                yield return new WaitForSeconds(actionDelay);
            }
        }
        
        isProcessingQueue = false;
        currentAction = null;
    }
    
    /// <summary>
    /// Execute a single action based on its type
    /// </summary>
    private IEnumerator ExecuteAction(DogAction action)
    {
        isExecutingAction = true;
        
        switch (action.executionType)
        {
            case ActionExecutionType.Animation:
                yield return StartCoroutine(ExecuteAnimationAction(action));
                break;
                
            case ActionExecutionType.Vector:
                yield return StartCoroutine(ExecuteVectorAction(action));
                break;
                
            case ActionExecutionType.State:
                yield return StartCoroutine(ExecuteStateAction(action));
                break;
        }
        
        isExecutingAction = false;
        
        // Notify StateManager that action is complete
        onActionCompleteCallback?.Invoke();
    }
    
    /// <summary>
    /// Execute an animation action
    /// </summary>
    private IEnumerator ExecuteAnimationAction(DogAction action)
    {
        if (animationController == null) yield break;
        
        // Play the animation with completion callback
        bool animationCompleted = false;
        yield return StartCoroutine(animationController.PlayActionAnimation(
            action.animationName, 
            action.duration,
            () => animationCompleted = true
        ));
        
        // Wait for animation to actually complete
        yield return new WaitUntil(() => animationCompleted);
        
        Debug.Log($"ActionQueue: Animation action '{action.actionName}' completed");
    }
    
    /// <summary>
    /// Execute a vector-based movement action
    /// </summary>
    private IEnumerator ExecuteVectorAction(DogAction action)
    {
        Debug.Log($"🎯 ActionQueue: EXECUTING VECTOR ACTION '{action.actionName}'");
        Debug.Log($"   - Rotation Amount: {action.rotationAmount}°");
        Debug.Log($"   - Movement Distance: {action.movementDistance}");
        Debug.Log($"   - Duration: {action.duration}s");
        Debug.Log($"   - MovementController: {(movementController != null ? "ASSIGNED" : "NULL!")}");
        
        if (movementController == null) 
        {
            Debug.LogError("❌ ActionQueue: MovementController is NULL! Cannot execute rotation!");
            yield break;
        }
        
        // Execute rotation (TurnLeft, TurnRight, etc.)
        if (action.rotationAmount != 0)
        {
            Debug.Log($"🔄 ActionQueue: Starting rotation {action.rotationAmount}°...");
            movementController.RotateDog(action.rotationAmount);
            yield return new WaitUntil(() => !movementController.IsRotating);
            Debug.Log($"✅ ActionQueue: Rotation completed for {action.actionName}");
        }
        
        // Execute movement (future feature - not implemented yet)
        if (action.movementDistance > 0)
        {
            Debug.Log($"⚠️ ActionQueue: Movement not yet implemented (movementDistance = {action.movementDistance})");
        }
    }
    
    /// <summary>
    /// Execute a state change action
    /// </summary>
    private IEnumerator ExecuteStateAction(DogAction action)
    {
        // State actions are handled by the StateManager
        // This is mainly for Walk state entry which just needs to start the walk animation
        yield return null;
    }
    
    /// <summary>
    /// Get number of pending actions in queue
    /// </summary>
    public int GetQueueCount()
    {
        return pendingActions.Count;
    }
    
    /// <summary>
    /// Check if currently executing an action
    /// </summary>
    public bool IsExecutingAction()
    {
        return isExecutingAction;
    }
    
    /// <summary>
    /// Get the currently executing action
    /// </summary>
    public DogAction GetCurrentAction()
    {
        return currentAction;
    }
    
    /// <summary>
    /// Get MovementController (for debugging/validation)
    /// </summary>
    public MovementController GetMovementController()
    {
        return movementController;
    }
} 