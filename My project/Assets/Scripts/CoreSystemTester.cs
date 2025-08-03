using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Clean testing tool for the core dog system
/// </summary>
public class CoreSystemTester : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private DogStateManager stateManager;
    [SerializeField] private MovementController movementController;
    [SerializeField] private ActionDatabase actionDatabase;
    [SerializeField] private RhythmGameManager rhythmGameManager;
    [SerializeField] private RhythmGameUI rhythmGameUI;
    
    [Header("Testing")]
    [SerializeField] private bool showGUI = true;
    [SerializeField] private bool enableKeyboardTesting = true;
    private bool enableAllActionKeybinds = true; // Always enabled, no longer a setting
    
    // Dictionary to store keybind mappings
    private Dictionary<KeyCode, string> actionKeybinds = new Dictionary<KeyCode, string>();
    
    void Start()
    {
        // Auto-find components if not assigned
        if (stateManager == null)
            stateManager = FindObjectOfType<DogStateManager>();
        
        if (movementController == null)
            movementController = FindObjectOfType<MovementController>();
            
        if (actionDatabase == null && stateManager != null)
            actionDatabase = stateManager.GetActionDatabase();
            
        if (rhythmGameManager == null)
            rhythmGameManager = FindObjectOfType<RhythmGameManager>();
            
        if (rhythmGameUI == null)
            rhythmGameUI = FindObjectOfType<RhythmGameUI>();
        
        // Setup action keybinds
        SetupActionKeybinds();
        
        // Validate setup
        ValidateSetup();
    }
    
    void Update()
    {
        if (!enableKeyboardTesting) return;
        
        // Basic movement controls (always available)
        if (Input.GetKeyDown(KeyCode.Q)) 
        {
            Debug.Log("🎮 Q pressed - turning left");
            movementController?.TurnLeft();
        }
        if (Input.GetKeyDown(KeyCode.E)) 
        {
            Debug.Log("🎮 E pressed - turning right");
            movementController?.TurnRight();
        }
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            Debug.Log("🎮 R pressed - turning around");
            movementController?.TurnAround();
        }
        
        // All action keybinds (when enabled)
        if (enableAllActionKeybinds)
        {
            foreach (var kvp in actionKeybinds)
            {
                if (Input.GetKeyDown(kvp.Key))
                {
                    Debug.Log($"🎮 Key {kvp.Key} pressed - triggering action '{kvp.Value}'");
                    TestAction(kvp.Value);
                }
            }
        }
        else
        {
            // Basic action tests (legacy)
            if (Input.GetKeyDown(KeyCode.Alpha1)) TestAction("Sit");
            if (Input.GetKeyDown(KeyCode.Alpha2)) TestAction("Stand");
            if (Input.GetKeyDown(KeyCode.Alpha3)) TestAction("Lie");
            if (Input.GetKeyDown(KeyCode.Alpha4)) TestAction("Walk");
        }
    }
    
    void OnGUI()
    {
        if (!showGUI) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 250, 150));
        GUILayout.Label("=== DOG RHYTHM GAME ===", GUI.skin.box);
        
        GUILayout.Space(10);
        
        // Simple status check
        bool systemReady = (stateManager != null && movementController != null && actionDatabase != null);
        GUILayout.Label($"System Ready: {(systemReady ? "✓" : "✗")}");
        GUILayout.Label($"Rhythm Manager: {(rhythmGameManager != null ? "✓" : "✗")}");
        
        GUILayout.Space(10);
        
        // Rhythm Game Controls
        GUILayout.Label("RHYTHM GAME:", GUI.skin.box);
        
        if (GUILayout.Button("Start Rhythm Game"))
        {
            StartRhythmGame();
        }
        
        if (GUILayout.Button("Regenerate ActionDatabase"))
        {
            if (actionDatabase != null)
            {
                actionDatabase.CreateDefaultActions();
                SetupActionKeybinds();
                Debug.Log("ActionDatabase regenerated!");
            }
        }
        
        GUILayout.EndArea();
    }
    
    private void SetupActionKeybinds()
    {
        actionKeybinds.Clear();
        
        if (actionDatabase == null || actionDatabase.actions == null)
        {
            Debug.LogWarning("CoreSystemTester: ActionDatabase not available for keybind setup");
            return;
        }
        
        Debug.Log($"🎮 Setting up keybinds for {actionDatabase.actions.Count} actions...");
        
        // Define specific keybind mappings for the requested actions
        Dictionary<string, KeyCode> actionToKey = new Dictionary<string, KeyCode>
        {
            // Basic States
            {"Sit", KeyCode.Alpha1},
            {"Lie", KeyCode.Alpha2}, 
            {"Walk", KeyCode.Alpha3},
            
            // Animation Actions (Stand State Required)
            {"Jump", KeyCode.Alpha4},
            {"Eat", KeyCode.Alpha5},
            {"Bark", KeyCode.Alpha6},
            {"Roll", KeyCode.Alpha7},
            {"ChaseTail", KeyCode.Alpha8},
            {"JumpAndPaw", KeyCode.Alpha9},
            {"PawUp", KeyCode.Alpha0},
            
            // Animation Actions (Other States)
            {"LickPaw", KeyCode.L},      // Requires Sit
            {"PlayDead", KeyCode.P},     // Requires Lie
            
            // Rotation Actions
            {"TurnLeft", KeyCode.A},
            {"TurnRight", KeyCode.D},
            {"TurnAround", KeyCode.S}
        };
        
        int boundCount = 0;
        int notFoundCount = 0;
        
        // Map actions from database to keys
        foreach (var action in actionDatabase.actions)
        {
            if (actionToKey.ContainsKey(action.actionName))
            {
                actionKeybinds[actionToKey[action.actionName]] = action.actionName;
                boundCount++;
                Debug.Log($"🎮 ✅ Bound {action.actionName} to {actionToKey[action.actionName]}");
            }
            else
            {
                notFoundCount++;
                Debug.LogWarning($"🎮 ⚠️ No keybind defined for action: {action.actionName}");
            }
        }
        
        Debug.Log($"🎮 Keybind setup complete: {boundCount} bound, {notFoundCount} not found");
        PrintKeybindMapping();
    }
    
    private void PrintKeybindMapping()
    {
        Debug.Log("=== ACTION KEYBIND MAPPING ===");
        foreach (var kvp in actionKeybinds)
        {
            Debug.Log($"{kvp.Key} → {kvp.Value}");
        }
        Debug.Log("===============================");
    }
    
    private void TestAction(string actionName)
    {
        Debug.Log($"🎮 Testing action: {actionName}");
        
        // Send to rhythm game for scoring if active
        if (rhythmGameManager != null && rhythmGameManager.IsGameActive())
        {
            Debug.Log($"🎮 ➡️ Sending '{actionName}' to rhythm game for scoring");
            rhythmGameManager.ProcessRhythmInput(actionName);
            // Continue to execute the action on the dog for visual feedback
        }
        
        // Always execute the action on the dog (both in and out of rhythm game)
        if (stateManager != null)
        {
            Debug.Log($"🎮 ➡️ Executing '{actionName}' on dog");
            stateManager.ExecuteAction(actionName);
        }
        else
        {
            Debug.LogError("🎮 ❌ DogStateManager not found!");
        }
    }
    
    private void ValidateSetup()
    {
        Debug.Log("=== CORE SYSTEM VALIDATION ===");
        
        if (stateManager == null)
        {
            Debug.LogError("❌ DogStateManager not found!");
            return;
        }
        
        if (movementController == null)
        {
            Debug.LogError("❌ MovementController not found!");
            return;
        }
        
        if (actionDatabase == null)
        {
            Debug.LogError("❌ ActionDatabase not found!");
            return;
        }
        
        if (rhythmGameManager == null)
        {
            Debug.LogWarning("⚠️ RhythmGameManager not found - rhythm game won't work!");
        }
        
        Debug.Log("✅ Core components validated!");
        Debug.Log("Controls: Q=Left, E=Right, R=Around");
        Debug.Log($"Available Actions: {actionDatabase.actions.Count}");
        Debug.Log("🎮 All action keybinds enabled (hidden)");
        
        if (rhythmGameManager != null)
        {
            Debug.Log("🎵 Rhythm game ready!");
        }
    }

    private void StartRhythmGame()
    {
        Debug.Log("🎵 StartRhythmGame() called from GUI!");
        
        if (rhythmGameManager == null)
        {
            Debug.LogError("🎵 ❌ rhythmGameManager is NULL!");
            
            // Try to find it again
            rhythmGameManager = FindObjectOfType<RhythmGameManager>();
            if (rhythmGameManager == null)
            {
                Debug.LogError("🎵 ❌ Could not find RhythmGameManager in scene!");
                Debug.LogError("🎵 SOLUTION: Add RhythmGameManager component to a GameObject in your scene");
                return;
            }
            else
            {
                Debug.Log("🎵 ✅ Found RhythmGameManager on second attempt");
            }
        }
        
        Debug.Log($"🎵 RhythmGameManager found: {rhythmGameManager.name}");
        Debug.Log("🎵 Calling rhythmGameManager.StartGame()...");
        
        rhythmGameManager.StartGame();
        
        Debug.Log("🎵 StartGame() call completed");
    }
} 