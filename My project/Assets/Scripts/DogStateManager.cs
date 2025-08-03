using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Main controller for dog state management system
/// Handles state transitions, action coordination, and component integration
/// </summary>
public class DogStateManager : MonoBehaviour
{
    [Header("Current State")]
    [SerializeField] private DogState currentState = DogState.Stand;
    
    [Header("Components")]
    [SerializeField] private ActionDatabase actionDatabase;
    [SerializeField] private ActionQueue actionQueue;
    [SerializeField] private AnimationController animationController;
    [SerializeField] private MovementController movementController;
    
    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;
    
    private bool isTransitioning = false;
    
    void Start()
    {
        // Auto-find components if not assigned
        InitializeComponents();
        
        // Initialize the action queue with required components
        if (actionQueue != null)
        {
            actionQueue.Initialize(animationController, movementController, OnActionComplete);
        }
        
        // Start in the initial state
        ChangeStateImmediate(currentState);
        
        if (enableDebugLogs)
            Debug.Log($"DogStateManager: Initialized in {currentState} state");
    }
    
    /// <summary>
    /// Execute a dog action (state change, animation, or movement)
    /// </summary>
    public void ExecuteAction(string actionName)
    {
        if (string.IsNullOrEmpty(actionName))
        {
            Debug.LogWarning("ExecuteAction: Action name is null or empty");
            return;
        }
        
        // Special debugging for Lie action
        if (actionName == "Lie")
        {
            Debug.Log($"🛏️ === LIE ACTION DEBUG START ===");
            Debug.Log($"🛏️ Current state: {currentState}");
            Debug.Log($"🛏️ Is transitioning: {isTransitioning}");
            Debug.Log($"🛏️ Action queue executing: {actionQueue?.IsExecutingAction()}");
        }
        
        var action = actionDatabase.GetAction(actionName);
        if (action == null)
        {
            Debug.LogError($"ExecuteAction: Action '{actionName}' not found in database!");
            return;
        }
        
        Debug.Log($"🎬 ExecuteAction: Executing '{action.actionName}' (Type: {action.executionType}, Required: {action.requiredState})");
        
        StartCoroutine(TransitionThenExecute(action));
    }
    
    /// <summary>
    /// Execute a batch of actions (for server sequences)
    /// </summary>
    public void ExecuteActionSequence(List<string> actionNames)
    {
        if (actionNames == null || actionNames.Count == 0) return;
        
        if (enableDebugLogs)
            Debug.Log($"DogStateManager: Executing sequence of {actionNames.Count} actions");
        
        // Convert action names to DogAction objects
        List<DogAction> actions = new List<DogAction>();
        foreach (string actionName in actionNames)
        {
            DogAction action = actionDatabase.GetAction(actionName);
            if (action != null)
            {
                actions.Add(action);
            }
        }
        
        // Process sequence with transitions
        StartCoroutine(ExecuteActionSequenceWithTransitions(actions));
    }
    
    /// <summary>
    /// Clear all pending actions - used when entering interrupt mode (fist mode)
    /// </summary>
    public void ClearActionQueue()
    {
        if (actionQueue != null)
        {
            actionQueue.ClearQueue();
        }
        
        // Stop any ongoing transitions
        StopAllCoroutines();
        isTransitioning = false;
        
        if (enableDebugLogs)
            Debug.Log("DogStateManager: Action queue cleared (interrupt mode)");
    }
    
    /// <summary>
    /// Execute a combined turn and walk action
    /// </summary>
    private IEnumerator ExecuteTurnAndWalkAction(string actionName)
    {
        // First transition to Walk state if not already walking
        if (currentState != DogState.Walk)
        {
            yield return StartCoroutine(TransitionToState(DogState.Walk));
        }
        
        // Now execute the appropriate rotation
        float rotationAmount = (actionName == "TurnLeftAndWalk") ? -90f : 90f;
        
        if (movementController != null)
        {
            movementController.RotateDog(rotationAmount);
            yield return new WaitUntil(() => !movementController.IsRotating);
        }
    }
    
    /// <summary>
    /// Handle state transition then execute the action
    /// </summary>
    private IEnumerator TransitionThenExecute(DogAction action)
    {
        Debug.Log($"🎬 TransitionThenExecute: Starting for '{action.actionName}'");
        Debug.Log($"   - Current State: {currentState}");
        Debug.Log($"   - Required State: {action.requiredState}");
        Debug.Log($"   - Action Type: {action.executionType}");
        
        // Special debugging for Lie action
        if (action.actionName == "Lie")
        {
            Debug.Log($"🛏️ TransitionThenExecute: Processing Lie action");
            Debug.Log($"🛏️ Current state: {currentState} → Target state: {action.requiredState}");
        }
        
        // Calculate transition path
        List<DogState> transitionPath = GetTransitionPath(currentState, action.requiredState);
        
        Debug.Log($"🛣️ TransitionThenExecute: Transition path calculated with {transitionPath.Count} steps:");
        for (int i = 0; i < transitionPath.Count; i++)
        {
            Debug.Log($"   Step {i}: {transitionPath[i]}");
        }
        
        // Execute each transition in the path
        foreach (var targetState in transitionPath)
        {
            if (targetState != currentState)
            {
                Debug.Log($"🔄 TransitionThenExecute: Transitioning to {targetState}");
                yield return StartCoroutine(TransitionToState(targetState));
                Debug.Log($"✅ TransitionThenExecute: Transition to {targetState} completed");
            }
        }
        
        // For state actions, the transition IS the action - don't queue anything else
        if (action.executionType == ActionExecutionType.State)
        {
            Debug.Log($"✅ TransitionThenExecute: State action '{action.actionName}' completed - no further execution needed");
            
            // Special debugging for Lie action
            if (action.actionName == "Lie")
            {
                Debug.Log($"🛏️ === LIE ACTION DEBUG END ===");
                Debug.Log($"🛏️ Final state: {currentState}");
                Debug.Log($"🛏️ Should now be playing LieIdle animation");
            }
            
            yield break; // Use yield break in coroutine
        }
        
        // For other action types (Animation, Vector), queue the action
        actionQueue.EnqueueAction(action);
        Debug.Log($"✅ TransitionThenExecute: Action '{action.actionName}' queued successfully");
    }
    
    /// <summary>
    /// Execute a sequence of actions with automatic transitions
    /// </summary>
    private IEnumerator ExecuteActionSequenceWithTransitions(List<DogAction> actions)
    {
        foreach (DogAction action in actions)
        {
            // Check if transition is needed
            if (currentState != action.requiredState)
            {
                // Get transition path
                List<DogState> transitionPath = GetTransitionPath(currentState, action.requiredState);
                
                // Execute transitions
                foreach (DogState targetState in transitionPath)
                {
                    if (currentState != targetState)
                    {
                        yield return StartCoroutine(TransitionToState(targetState));
                    }
                }
            }
            
            // Queue the action
            actionQueue.EnqueueAction(action);
            
            // Wait for action to complete before processing next
            yield return new WaitUntil(() => !actionQueue.IsExecutingAction());
        }
    }
    
    /// <summary>
    /// Calculate transition path between states following the rules
    /// </summary>
    private List<DogState> GetTransitionPath(DogState fromState, DogState toState)
    {
        List<DogState> path = new List<DogState>();
        
        if (fromState == toState) return path;
        
        // Rule: Walk can only be entered from Stand
        if (toState == DogState.Walk && fromState != DogState.Stand)
        {
            path.Add(DogState.Stand);
            path.Add(DogState.Walk);
        }
        // Rule: Walk can only exit to Stand
        else if (fromState == DogState.Walk && toState != DogState.Stand)
        {
            path.Add(DogState.Stand);
            if (toState != DogState.Stand)
            {
                path.Add(toState);
            }
        }
        // All other transitions are direct
        else
        {
            path.Add(toState);
        }
        
        return path;
    }
    
    /// <summary>
    /// Execute transition to a specific state
    /// </summary>
    private IEnumerator TransitionToState(DogState targetState)
    {
        if (isTransitioning || currentState == targetState) 
        {
            Debug.Log($"⏩ TransitionToState: Skipping transition to {targetState} (isTransitioning: {isTransitioning}, currentState: {currentState})");
            yield break;
        }
        
        isTransitioning = true;
        
        Debug.Log($"🔄 TransitionToState: Starting {currentState} → {targetState}");
        
        // Wait for any current action to complete before transitioning
        if (actionQueue != null && actionQueue.IsExecutingAction())
        {
            Debug.Log("⏳ TransitionToState: Waiting for current action to complete before state transition");
            yield return new WaitUntil(() => !actionQueue.IsExecutingAction());
            Debug.Log("✅ TransitionToState: Current action completed, proceeding with transition");
        }
        
        // Play transition animation
        if (animationController != null)
        {
            Debug.Log($"🎬 TransitionToState: Playing transition animation for {currentState} → {targetState}");
            yield return StartCoroutine(animationController.PlayTransitionAnimation(currentState, targetState));
            Debug.Log($"✅ TransitionToState: Transition animation completed");
        }
        else
        {
            Debug.LogError("❌ TransitionToState: AnimationController is null!");
        }
        
        // Change state
        Debug.Log($"🔄 TransitionToState: Changing state to {targetState}");
        ChangeStateImmediate(targetState);
        
        isTransitioning = false;
        
        Debug.Log($"✅ TransitionToState: State transition to {targetState} completed successfully");
    }
    
    /// <summary>
    /// Immediately change state and start idle animation
    /// </summary>
    private void ChangeStateImmediate(DogState newState)
    {
        currentState = newState;
        
        // Start idle animation for new state
        if (animationController != null)
        {
            animationController.PlayIdleAnimation(currentState);
        }
        
        if (enableDebugLogs)
            Debug.Log($"DogStateManager: State changed to {currentState}");
    }
    
    /// <summary>
    /// Called when an action completes - return to idle animation
    /// </summary>
    private void OnActionComplete()
    {
        // Wait a frame to ensure animation state is stable
        StartCoroutine(ReturnToIdleAfterFrame());
    }
    
    /// <summary>
    /// Return to idle animation after a frame delay to ensure smooth transition
    /// </summary>
    private IEnumerator ReturnToIdleAfterFrame()
    {
        yield return null; // Wait one frame
        
        // Return to idle animation for current state
        if (animationController != null && !isTransitioning)
        {
            animationController.PlayIdleAnimation(currentState);
            
            if (enableDebugLogs)
                Debug.Log($"DogStateManager: Returned to idle animation for {currentState} state");
        }
    }
    
    /// <summary>
    /// Initialize all required components
    /// </summary>
    private void InitializeComponents()
    {
        // Auto-find ActionDatabase if not assigned
        if (actionDatabase == null)
        {
            actionDatabase = Resources.FindObjectsOfTypeAll<ActionDatabase>()[0];
            if (actionDatabase == null)
            {
                Debug.LogError("DogStateManager: No ActionDatabase found! Please create one via Assets -> Create -> Dog -> ActionDatabase");
            }
        }
        
        // Auto-find components if not assigned
        if (actionQueue == null)
            actionQueue = GetComponent<ActionQueue>();
        
        if (animationController == null)
            animationController = GetComponent<AnimationController>();
            
        if (movementController == null)
            movementController = GetComponent<MovementController>();
        
        // Validate required components
        if (actionQueue == null)
            Debug.LogError("DogStateManager: ActionQueue component not found!");
        if (animationController == null)
            Debug.LogError("DogStateManager: AnimationController component not found!");
        if (movementController == null)
            Debug.LogError("DogStateManager: MovementController component not found!");
    }
    
    /// <summary>
    /// Get current state (for debugging/external queries)
    /// </summary>
    public DogState GetCurrentState()
    {
        return currentState;
    }
    
    /// <summary>
    /// Get ActionDatabase (for debugging/validation)
    /// </summary>
    public ActionDatabase GetActionDatabase()
    {
        return actionDatabase;
    }
    
    /// <summary>
    /// Get ActionQueue (for debugging/validation)
    /// </summary>
    public ActionQueue GetActionQueue()
    {
        return actionQueue;
    }
    
    /// <summary>
    /// Get MovementController (for debugging/validation)
    /// </summary>
    public MovementController GetMovementController()
    {
        return movementController;
    }
    
    /// <summary>
    /// Check if currently transitioning between states
    /// </summary>
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
    
    /// <summary>
    /// Check if action queue is executing
    /// </summary>
    public bool IsExecutingActions()
    {
        return actionQueue != null && actionQueue.IsExecutingAction();
    }
    
    /// <summary>
    /// Get number of queued actions
    /// </summary>
    public int GetQueuedActionCount()
    {
        return actionQueue != null ? actionQueue.GetQueueCount() : 0;
    }
    

    
    /// <summary>
    /// Execute a sit action with special handling to prevent double animation
    /// </summary>
    private IEnumerator ExecuteSitAction(DogAction action)
    {
        // If we're already in Sit state, just execute the action directly
        if (currentState == DogState.Sit)
        {
            actionQueue.EnqueueAction(action);
            yield break;
        }
        
        // Transition to Sit state without playing idle animation
        if (enableDebugLogs)
            Debug.Log($"DogStateManager: Transitioning to Sit state for sit action");
        
        isTransitioning = true;
        
        // Wait for any current action to complete
        if (actionQueue != null && actionQueue.IsExecutingAction())
        {
            yield return new WaitUntil(() => !actionQueue.IsExecutingAction());
        }
        
        // Play transition animation if available
        if (animationController != null)
        {
            yield return StartCoroutine(animationController.PlayTransitionAnimation(currentState, DogState.Sit));
        }
        
        // Change state but DON'T play idle animation (the sit action will handle it)
        currentState = DogState.Sit;
        
        if (enableDebugLogs)
            Debug.Log($"DogStateManager: Changed to Sit state, skipping idle animation");
        
        isTransitioning = false;
        
        // Now execute the sit action
        actionQueue.EnqueueAction(action);
    }
} 