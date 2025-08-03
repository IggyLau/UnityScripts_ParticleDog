using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Converts raw gesture data from server into actionable commands for the dog
/// </summary>
public class GestureInterpreter : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;
    
    void Start()
    {
        if (enableDebugLogs)
            Debug.Log("GestureInterpreter: Initialized");
    }

    /// <summary>
    /// Converts finger sequence history into a list of dog actions
    /// </summary>
    public List<string> ConvertFingerSequenceToActions(FingerSequenceRoot fingerData)
    {
        List<string> actions = new List<string>();
        
        if (fingerData?.history == null || fingerData.history.Count == 0)
            return actions;

        // Process each gesture in the history
        foreach (FingerHistory gesture in fingerData.history)
        {
            string action = ConvertGestureToAction(gesture);
            if (!string.IsNullOrEmpty(action))
            {
                actions.Add(action);
            }
        }

        return actions;
    }

    /// <summary>
    /// Convert gesture data to action name
    /// </summary>
    private string ConvertGestureToAction(FingerHistory gesture)
    {
        try
        {
            string gestureName = gesture.point_history?.Trim();
            
            if (string.IsNullOrEmpty(gestureName))
            {
                Debug.LogWarning("GestureInterpreter: Empty gesture name received");
                return "";
            }

            if (enableDebugLogs)
                Debug.Log($"GestureInterpreter: Converting gesture '{gestureName}' to action");

            // SIMPLIFIED GESTURE MAPPING - Only use basic actions
            switch (gestureName.ToLower())
            {
                case "left":
                    return "TurnLeft";           // Simple rotation
                case "right":
                    return "TurnRight";          // Simple rotation
                case "stop":
                    return "Sit";                // Sit down
                case "up":
                    return "Stand";              // Stand up
                case "down":
                    return "Sit";                // Also sit (down gesture)
                case "clockwise":
                    return "Jump";               // Jump action
                case "counter clockwise":
                    return "Bark";               // Bark action
                default:
                    Debug.LogWarning($"GestureInterpreter: Unknown gesture '{gestureName}' - ignoring");
                    return "";
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"GestureInterpreter: Error in ConvertGestureToAction: {e.Message}");
            Debug.LogError($"Stack trace: {e.StackTrace}");
            return "";
        }
    }

    /// <summary>
    /// Get the most recent gesture from finger sequence data
    /// </summary>
    public string GetLatestGesture(FingerSequenceRoot fingerData)
    {
        try
        {
            if (fingerData?.history == null || fingerData.history.Count == 0)
            {
                Debug.Log("GestureInterpreter: No gesture history available");
                return "";
            }

            // Get the most recent gesture (last in the list)
            FingerHistory latestFingerHistory = fingerData.history[fingerData.history.Count - 1];
            
            if (latestFingerHistory == null)
            {
                Debug.LogWarning("GestureInterpreter: Latest finger history is null");
                return "";
            }

            string actionName = ConvertGestureToAction(latestFingerHistory);
            
            if (enableDebugLogs)
                Debug.Log($"GestureInterpreter: Latest gesture converted to action: '{actionName}'");
            
            return actionName;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"GestureInterpreter: Error in GetLatestGesture: {e.Message}");
            Debug.LogError($"Stack trace: {e.StackTrace}");
            return "";
        }
    }
} 