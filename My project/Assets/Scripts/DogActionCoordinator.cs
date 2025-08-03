using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Added for List

/// <summary>
/// CORE SYSTEM: Manages two main flows for dog control
/// 1. NORMAL MODE: Server sends action sequences -> Dog executes them in order
/// 2. FIST MODE: Real-time gestures -> Dog responds immediately
/// </summary>
public class DogActionCoordinator : MonoBehaviour
{
    [Header("Component References")]
    [SerializeField] private ActionSequenceLoader loader;
    [SerializeField] private DogStateManager stateManager;
    [SerializeField] private GestureInterpreter gestureInterpreter;

    [Header("Polling Settings")]
    [SerializeField] private float pollInterval = 4.0f;           // Normal mode: how often to check for new sequences
    [SerializeField] private float fistCheckInterval = 1.0f;     // How often to check fist status
    [SerializeField] private float fistGestureInterval = 1.0f;   // Fist mode: how often to check for gestures

    // === CORE STATE ===
    private bool isInFistMode = false;  // TRUE = Immediate gesture response, FALSE = Batch sequences
    private bool isPolling = false;     // Controls polling loops
    private string lastProcessedGesture = "";
    private string lastProcessedSequence = "";

    void Start()
    {
        ValidateComponents();
        StartCoroutine(MainPollingLoop());
    }

    /// <summary>
    /// MAIN ENTRY POINT: Starts the core polling system
    /// </summary>
    private IEnumerator MainPollingLoop()
    {
        isPolling = true;
        
        while (isPolling)
        {
            // Always check fist status first
            if (loader != null)
            {
                loader.GetFistStatus(OnFistStatusReceived);
            }
            
            yield return new WaitForSeconds(fistCheckInterval);
        }
    }

    /// <summary>
    /// FLOW CONTROLLER: Decides which mode to use based on fist status
    /// </summary>
    private void OnFistStatusReceived(bool fistClosed)
    {
        try
        {
            if (fistClosed && !isInFistMode)
            {
                // SWITCH TO FIST MODE: Real-time gesture control
                Debug.Log("DogActionCoordinator: SWITCHING TO FIST MODE");
                isInFistMode = true;
                lastProcessedGesture = "";
                
                if (stateManager != null)
                    stateManager.ClearActionQueue();
                
                StartCoroutine(FistModePolling());
            }
            else if (!fistClosed && isInFistMode)
            {
                // SWITCH TO NORMAL MODE: Batch sequence control
                Debug.Log("DogActionCoordinator: SWITCHING TO NORMAL MODE");
                isInFistMode = false;
                lastProcessedSequence = "";
                
                StartCoroutine(NormalModePolling());
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"DogActionCoordinator: Error in fist status handling: {e.Message}");
            // Reset to safe state
            isInFistMode = false;
            StopAllCoroutines();
            StartCoroutine(NormalModePolling());
        }
    }

    /// <summary>
    /// NORMAL MODE: Poll for action sequences and queue them
    /// </summary>
    private IEnumerator NormalModePolling()
    {
        Debug.Log("DogActionCoordinator: Starting normal mode polling");
        
        while (!isInFistMode && isPolling)
        {
            bool shouldContinue = true;
            
            try
            {
                if (loader != null)
                {
                    loader.GetSequence(OnSequenceReceived);
                }
                else
                {
                    Debug.LogError("DogActionCoordinator: ActionSequenceLoader is null");
                    shouldContinue = false;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"DogActionCoordinator: Exception in NormalModePolling: {e.Message}");
            }
            
            if (!shouldContinue) yield break;
            yield return new WaitForSeconds(pollInterval);
        }
        
        Debug.Log("DogActionCoordinator: Normal mode polling ended");
    }

    /// <summary>
    /// FIST MODE: Poll for gestures and execute immediately
    /// </summary>
    private IEnumerator FistModePolling()
    {
        Debug.Log("DogActionCoordinator: Starting fist mode polling");
        
        while (isInFistMode && isPolling)
        {
            bool shouldContinue = true;
            
            try
            {
                if (loader != null)
                {
                    loader.GetFingerSequence(OnFingerSequenceReceived);
                }
                else
                {
                    Debug.LogError("DogActionCoordinator: ActionSequenceLoader is null in fist mode");
                    shouldContinue = false;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"DogActionCoordinator: Exception in FistModePolling: {e.Message}");
            }
            
            if (!shouldContinue) yield break;
            yield return new WaitForSeconds(fistGestureInterval);
        }
        
        Debug.Log("DogActionCoordinator: Fist mode polling ended");
    }

    /// <summary>
    /// Handle sequence data from normal mode polling
    /// </summary>
    private void OnSequenceReceived(SequenceRoot sequenceData)
    {
        try
        {
            if (sequenceData?.sequence == null || sequenceData.sequence.Count == 0)
            {
                Debug.Log("DogActionCoordinator: No sequence data received");
                return;
            }

            // Extract action names from ActionStep objects
            List<string> actionNames = new List<string>();
            foreach (ActionStep step in sequenceData.sequence)
            {
                if (!string.IsNullOrEmpty(step.action))
                {
                    actionNames.Add(step.action);
                }
            }

            if (actionNames.Count == 0)
            {
                Debug.Log("DogActionCoordinator: No valid actions in sequence");
                return;
            }

            string currentSequence = string.Join(",", actionNames);
            
            if (currentSequence != lastProcessedSequence)
            {
                Debug.Log($"DogActionCoordinator: Processing new sequence: {currentSequence}");
                
                if (stateManager != null)
                {
                    stateManager.ExecuteActionSequence(actionNames);
                }
                
                lastProcessedSequence = currentSequence;
            }
            else
            {
                Debug.Log("DogActionCoordinator: Sequence already processed, skipping");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"DogActionCoordinator: Error in OnSequenceReceived: {e.Message}");
        }
    }

    /// <summary>
    /// Handle finger gesture data from fist mode polling
    /// </summary>
    private void OnFingerSequenceReceived(FingerSequenceRoot fingerData)
    {
        try
        {
            if (gestureInterpreter == null || fingerData?.history == null || fingerData.history.Count == 0)
            {
                return;
            }

            string latestGesture = gestureInterpreter.GetLatestGesture(fingerData);
            
            if (!string.IsNullOrEmpty(latestGesture) && latestGesture != lastProcessedGesture)
            {
                Debug.Log($"DogActionCoordinator: Processing gesture '{latestGesture}'");
                
                if (stateManager != null)
                {
                    stateManager.ExecuteAction(latestGesture);
                }
                
                lastProcessedGesture = latestGesture;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"DogActionCoordinator: Error in OnFingerSequenceReceived: {e.Message}");
            lastProcessedGesture = "";
        }
    }

    /// <summary>
    /// Manual action execution for testing
    /// </summary>
    public void ExecuteSingleAction(string actionName)
    {
        if (stateManager != null)
        {
            stateManager.ExecuteAction(actionName);
        }
    }

    /// <summary>
    /// Validate required components
    /// </summary>
    private void ValidateComponents()
    {
        if (loader == null)
            loader = FindAnyObjectByType<ActionSequenceLoader>();
        
        if (stateManager == null)
            stateManager = FindAnyObjectByType<DogStateManager>();
        
        if (gestureInterpreter == null)
            gestureInterpreter = FindAnyObjectByType<GestureInterpreter>();
        
        // Validate components exist
        if (loader == null)
            Debug.LogError("DogActionCoordinator: ActionSequenceLoader not found!");
        if (stateManager == null)
            Debug.LogError("DogActionCoordinator: DogStateManager not found!");
        if (gestureInterpreter == null)
            Debug.LogError("DogActionCoordinator: GestureInterpreter not found!");
    }

    /// <summary>
    /// Get current system status for debugging
    /// </summary>
    public string GetStatus()
    {
        string mode = isInFistMode ? "INTERRUPT (Fist)" : "NORMAL (Batch)";
        int queuedActions = stateManager != null ? stateManager.GetQueuedActionCount() : 0;
        DogState currentState = stateManager != null ? stateManager.GetCurrentState() : DogState.Stand;
        
        return $"Mode: {mode} | State: {currentState} | Queue: {queuedActions}";
    }

    void OnDestroy()
    {
        isPolling = false;
    }
}