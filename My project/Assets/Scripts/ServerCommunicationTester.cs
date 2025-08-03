using UnityEngine;

/// <summary>
/// Test script to verify server communication and fist detection
/// Attach to any GameObject to test server connectivity
/// </summary>
public class ServerCommunicationTester : MonoBehaviour
{
    [Header("Test Controls")]
    [SerializeField] private KeyCode testFistKey = KeyCode.F;
    [SerializeField] private KeyCode testFingerKey = KeyCode.G;
    [SerializeField] private KeyCode testSequenceKey = KeyCode.S;
    
    private ActionSequenceLoader loader;
    
    void Start()
    {
        loader = FindAnyObjectByType<ActionSequenceLoader>();
        if (loader == null)
        {
            Debug.LogError("ServerCommunicationTester: No ActionSequenceLoader found!");
        }
    }
    
    void Update()
    {
        // Test fist status
        if (Input.GetKeyDown(testFistKey))
        {
            Debug.Log("=== TESTING FIST STATUS ===");
            if (loader != null)
            {
                loader.GetFistStatus((fistClosed) => {
                    Debug.Log($"Fist status test result: {fistClosed}");
                });
            }
        }
        
        // Test finger sequence
        if (Input.GetKeyDown(testFingerKey))
        {
            Debug.Log("=== TESTING FINGER SEQUENCE ===");
            if (loader != null)
            {
                loader.GetFingerSequence((fingerData) => {
                    if (fingerData != null && fingerData.history != null)
                    {
                        Debug.Log($"Finger sequence test result: {fingerData.history.Count} gestures");
                        foreach (var gesture in fingerData.history)
                        {
                            Debug.Log($"Gesture: {gesture.point_history}");
                        }
                    }
                    else
                    {
                        Debug.Log("Finger sequence test result: No data");
                    }
                });
            }
        }
        
        // Test sequence
        if (Input.GetKeyDown(testSequenceKey))
        {
            Debug.Log("=== TESTING SEQUENCE ===");
            if (loader != null)
            {
                loader.GetSequence((sequence) => {
                    if (sequence != null && sequence.sequence != null)
                    {
                        Debug.Log($"Sequence test result: {sequence.sequence.Count} actions");
                        foreach (var action in sequence.sequence)
                        {
                            Debug.Log($"Action: {action.action}");
                        }
                    }
                    else
                    {
                        Debug.Log("Sequence test result: No data");
                    }
                });
            }
        }
    }
} 