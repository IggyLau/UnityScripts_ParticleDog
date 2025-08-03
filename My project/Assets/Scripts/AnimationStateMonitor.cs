using UnityEngine;

/// <summary>
/// Debug script to monitor animation states and identify interruption issues
/// Attach to the dog GameObject to monitor animation flow
/// </summary>
public class AnimationStateMonitor : MonoBehaviour
{
    [Header("Monitoring")]
    [SerializeField] private bool enableMonitoring = true;
    [SerializeField] private float updateInterval = 0.5f;
    
    private Animator animator;
    private AnimationController animationController;
    private DogStateManager stateManager;
    private ActionQueue actionQueue;
    
    private string lastAnimationState = "";
    private string lastStateManagerState = "";
    private bool lastIsPlayingAction = false;
    private bool lastIsExecutingAction = false;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        animationController = GetComponent<AnimationController>();
        stateManager = GetComponent<DogStateManager>();
        actionQueue = GetComponent<ActionQueue>();
        
        if (enableMonitoring)
        {
            InvokeRepeating(nameof(MonitorAnimationState), 0f, updateInterval);
        }
    }
    
    void MonitorAnimationState()
    {
        if (!enableMonitoring) return;
        
        // Get current states
        string currentAnimationState = animator != null ? animator.GetCurrentAnimatorStateInfo(0).IsName("") ? "Unknown" : animator.GetCurrentAnimatorStateInfo(0).fullPathHash.ToString() : "No Animator";
        string currentStateManagerState = stateManager != null ? stateManager.GetCurrentState().ToString() : "No StateManager";
        bool currentIsPlayingAction = animationController != null ? animationController.IsPlayingAction() : false;
        bool currentIsExecutingAction = actionQueue != null ? actionQueue.IsExecutingAction() : false;
        
        // Check for changes
        bool stateChanged = false;
        
        if (currentAnimationState != lastAnimationState)
        {
            Debug.Log($"AnimationStateMonitor: Animation state changed from '{lastAnimationState}' to '{currentAnimationState}'");
            lastAnimationState = currentAnimationState;
            stateChanged = true;
        }
        
        if (currentStateManagerState != lastStateManagerState)
        {
            Debug.Log($"AnimationStateMonitor: StateManager state changed from '{lastStateManagerState}' to '{currentStateManagerState}'");
            lastStateManagerState = currentStateManagerState;
            stateChanged = true;
        }
        
        if (currentIsPlayingAction != lastIsPlayingAction)
        {
            Debug.Log($"AnimationStateMonitor: IsPlayingAction changed from {lastIsPlayingAction} to {currentIsPlayingAction}");
            lastIsPlayingAction = currentIsPlayingAction;
            stateChanged = true;
        }
        
        if (currentIsExecutingAction != lastIsExecutingAction)
        {
            Debug.Log($"AnimationStateMonitor: IsExecutingAction changed from {lastIsExecutingAction} to {currentIsExecutingAction}");
            lastIsExecutingAction = currentIsExecutingAction;
            stateChanged = true;
        }
        
        // Log current state if there were changes
        if (stateChanged)
        {
            Debug.Log($"AnimationStateMonitor: Current Status - Animation: {currentAnimationState}, State: {currentStateManagerState}, PlayingAction: {currentIsPlayingAction}, ExecutingAction: {currentIsExecutingAction}");
        }
    }
    
    void OnDestroy()
    {
        CancelInvoke(nameof(MonitorAnimationState));
    }
} 