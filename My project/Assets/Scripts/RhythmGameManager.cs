using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Manages the rhythm game mechanics - timing, scoring, and game flow
/// </summary>
public class RhythmGameManager : MonoBehaviour
{
    [Header("Game State")]
    [SerializeField] private bool isGameActive = false;
    [SerializeField] private float currentScore = 0f;
    
    [Header("Components")]
    [SerializeField] private DogStateManager dogStateManager;
    [SerializeField] private ActionDatabase actionDatabase;
    [SerializeField] private RhythmGameUI rhythmUI;
    
    [Header("Timing Settings")]
    [SerializeField] private float bpm = 120f;
    [SerializeField] private int beatsPerAction = 8; // Actions every 8 beats (4 seconds at 120 BPM)
    [SerializeField] private float perfectTimingWindow = 0.3f; // Increased from 0.15f - more forgiving
    [SerializeField] private float goodTimingWindow = 0.6f; // Increased from 0.3f - more forgiving
    
    // Game state
    private List<string> gameSequence = new List<string>();
    private int currentBeatIndex = 0;
    private float gameStartTime;
    private float beatInterval; // Individual beat interval (120 BPM = 0.5s)
    private float actionInterval; // Action interval (8 beats = 4s)
    private bool waitingForInput = false;
    private float nextActionTime = 0f;
    private float nextBeatTime = 0f; // For visual beat tracking
    private int currentActionIndex = 0;
    
    // Scoring
    private int perfectHits = 0;
    private int goodHits = 0;
    private int missedHits = 0;
    
    void Start()
    {
        Debug.Log("🎵 RhythmGameManager.Start() called");
        Debug.Log($"🎵 Initial isGameActive: {isGameActive}");
        
        // Ensure game starts inactive
        isGameActive = false;
        Debug.Log($"🎵 isGameActive reset to: {isGameActive}");
        
        // Auto-find components
        if (dogStateManager == null)
        {
            dogStateManager = FindObjectOfType<DogStateManager>();
            Debug.Log($"🎵 Auto-found DogStateManager: {(dogStateManager != null ? "✅" : "❌")}");
        }
            
        if (actionDatabase == null && dogStateManager != null)
        {
            actionDatabase = dogStateManager.GetActionDatabase();
            Debug.Log($"🎵 Got ActionDatabase from StateManager: {(actionDatabase != null ? "✅" : "❌")}");
        }
        
        if (rhythmUI == null)
        {
            rhythmUI = FindObjectOfType<RhythmGameUI>();
            Debug.Log($"🎵 Auto-found RhythmGameUI: {(rhythmUI != null ? "✅" : "❌")}");
        }
        
        Debug.Log("🎵 RhythmGameManager initialization complete");
    }
    
    /// <summary>
    /// Start a new rhythm game
    /// </summary>
    public void StartGame()
    {
        Debug.Log("🎵 RhythmGameManager.StartGame() called!");
        Debug.Log($"🎵 Current isGameActive status: {isGameActive}");
        
        if (isGameActive)
        {
            Debug.LogWarning("🎵 ⚠️ RhythmGameManager: Game already active! Stopping current game first...");
            StopGame(); // Stop the current game first
        }
        
        Debug.Log("🎵 RhythmGameManager: Starting rhythm game!");
        Debug.Log($"🎵 Components check - dogStateManager: {(dogStateManager != null ? "✅" : "❌")}");
        Debug.Log($"🎵 Components check - actionDatabase: {(actionDatabase != null ? "✅" : "❌")}");
        
        // Reset game state
        isGameActive = true;
        currentScore = 0f;
        currentBeatIndex = 0;
        perfectHits = 0;
        goodHits = 0;
        missedHits = 0;
        
        Debug.Log("🎵 Game state reset complete");
        Debug.Log($"🎵 isGameActive now set to: {isGameActive}");
        
        // Calculate beat interval from BPM
        beatInterval = 60f / bpm; // Convert BPM to seconds per beat
        actionInterval = beatInterval * beatsPerAction; // Actions every 8 beats
        Debug.Log($"🎵 BPM: {bpm}, Beat interval: {beatInterval:F3}s");
        Debug.Log($"🎵 Actions every {beatsPerAction} beats = {actionInterval:F1}s interval");
        
        // Generate a simple test sequence
        Debug.Log("🎵 Generating game sequence...");
        GenerateGameSequence();
        Debug.Log($"🎵 Sequence generated with {gameSequence.Count} actions");
        
        // Start game timer
        gameStartTime = Time.time;
        nextActionTime = gameStartTime + actionInterval; // First action
        nextBeatTime = gameStartTime + beatInterval; // First visual beat
        Debug.Log($"🎵 Game start time set to: {gameStartTime}");
        Debug.Log($"🎵 First action expected at: {nextActionTime}");
        Debug.Log($"🎵 First beat at: {nextBeatTime}");
        
        // Show UI
        if (rhythmUI != null)
        {
            rhythmUI.SetUIActive(true);
            Debug.Log("🎵 UI activated");
        }
        else
        {
            Debug.LogWarning("🎵 ⚠️ RhythmGameUI not found - no visual feedback!");
        }
        
        // Start the beat tracking coroutine
        StartCoroutine(BeatTracker());
        StartCoroutine(VisualBeatTracker());
        
        Debug.Log($"🎵 Generated sequence: {string.Join(", ", gameSequence)}");
        Debug.Log("🎵 Game started! Use keybinds to hit the actions!");
        Debug.Log($"🎵 Action interval: {actionInterval:F1}s ({beatsPerAction} beats at {bpm} BPM)");
        Debug.Log($"🎵 Perfect timing window: ±{perfectTimingWindow}s");
        Debug.Log($"🎵 Good timing window: ±{goodTimingWindow}s");
        Debug.Log("🎵 ===== RHYTHM GAME ACTIVE =====");
    }
    
    /// <summary>
    /// Stop the current game
    /// </summary>
    public void StopGame()
    {
        if (!isGameActive)
        {
            Debug.LogWarning("RhythmGameManager: No game active!");
            return;
        }
        
        Debug.Log("🎵 Stopping rhythm game...");
        
        // Stop all coroutines
        StopAllCoroutines();
        
        isGameActive = false;
        waitingForInput = false;
        
        // Hide UI
        if (rhythmUI != null)
        {
            rhythmUI.SetUIActive(false);
            Debug.Log("�� UI deactivated");
        }
        
        // Calculate final score
        int totalBeats = perfectHits + goodHits + missedHits;
        float accuracy = totalBeats > 0 ? (float)(perfectHits + goodHits) / totalBeats * 100f : 0f;
        
        Debug.Log("🎵 ========== RHYTHM GAME RESULTS ==========");
        Debug.Log($"🎵 Final Score: {currentScore:F0}");
        Debug.Log($"🎵 Perfect Hits: {perfectHits}");
        Debug.Log($"🎵 Good Hits: {goodHits}");
        Debug.Log($"🎵 Missed: {missedHits}");
        Debug.Log($"🎵 Total Beats: {totalBeats}");
        Debug.Log($"🎵 Accuracy: {accuracy:F1}%");
        Debug.Log("🎵 ========================================");
    }
    
    /// <summary>
    /// Process player input for rhythm timing
    /// </summary>
    public void ProcessRhythmInput(string actionName)
    {
        if (!isGameActive) 
        {
            Debug.Log($"🎵 Input '{actionName}' ignored - game not active");
            return;
        }
        
        if (!waitingForInput)
        {
            Debug.Log($"🎵 Input '{actionName}' ignored - not waiting for input");
            return;
        }
        
        float currentTime = Time.time;
        float timingDifference = Mathf.Abs(currentTime - nextActionTime);
        
        Debug.Log($"🎵 Input '{actionName}' at {currentTime:F2}s, expected at {nextActionTime:F2}s, diff: {timingDifference:F3}s");
        
        // Check if this is the correct action
        if (currentActionIndex < gameSequence.Count && gameSequence[currentActionIndex] == actionName)
        {
            // Correct action, check timing
            if (timingDifference <= perfectTimingWindow)
            {
                perfectHits++;
                currentScore += 1000f;
                Debug.Log("🎵 ⭐ PERFECT! +1000 points");
            }
            else if (timingDifference <= goodTimingWindow)
            {
                goodHits++;
                currentScore += 500f;
                Debug.Log("🎵 ✓ GOOD! +500 points");
            }
            else
            {
                missedHits++;
                Debug.Log("🎵 ❌ TOO LATE/EARLY!");
            }
            
            // Mark input as received
            waitingForInput = false;
            
            // Advance to next action
            currentActionIndex++;
            if (currentActionIndex < gameSequence.Count)
            {
                nextActionTime += actionInterval;
                Debug.Log($"🎵 Next action ({currentActionIndex}): '{gameSequence[currentActionIndex]}' at {nextActionTime:F2}s");
            }
        }
        else
        {
            string expected = currentActionIndex < gameSequence.Count ? gameSequence[currentActionIndex] : "NONE";
            Debug.Log($"🎵 ❌ WRONG ACTION! Expected '{expected}', got '{actionName}'");
            missedHits++;
            waitingForInput = false;
            
            // Still advance to next action
            currentActionIndex++;
            if (currentActionIndex < gameSequence.Count)
            {
                nextActionTime += actionInterval;
                Debug.Log($"🎵 Next action ({currentActionIndex}): '{gameSequence[currentActionIndex]}' at {nextActionTime:F2}s");
            }
        }
    }
    
    /// <summary>
    /// Generate a simple test sequence
    /// </summary>
    private void GenerateGameSequence()
    {
        Debug.Log("🎵 GenerateGameSequence() called");
        gameSequence.Clear();
        Debug.Log("🎵 Game sequence cleared");
        
        // Simple test sequence
        string[] testActions = { "Sit", "Jump", "Bark", "Lie", "Walk" };
        Debug.Log($"🎵 Using test actions: {string.Join(", ", testActions)}");
        
        for (int i = 0; i < 8; i++) // 8 beat sequence
        {
            string action = testActions[i % testActions.Length];
            gameSequence.Add(action);
            Debug.Log($"🎵 Added beat {i}: {action}");
        }
        
        Debug.Log($"🎵 Final sequence: {string.Join(", ", gameSequence)}");
        Debug.Log($"🎵 Total beats in sequence: {gameSequence.Count}");
    }
    
    /// <summary>
    /// Tracks beats and handles missed inputs
    /// </summary>
    private IEnumerator BeatTracker()
    {
        Debug.Log("🎵 BeatTracker started");
        
        while (isGameActive && currentActionIndex < gameSequence.Count)
        {
            float currentTime = Time.time;
            
            // Check if we've reached the next action time
            if (currentTime >= nextActionTime)
            {
                string expectedAction = gameSequence[currentActionIndex];
                Debug.Log($"🎵 ⏰ Action {currentActionIndex}: Expected '{expectedAction}' at {currentTime:F2}s");
                
                waitingForInput = true;
                
                // Wait for the timing window to pass
                float windowEnd = nextActionTime + goodTimingWindow;
                yield return new WaitUntil(() => Time.time >= windowEnd || !waitingForInput);
                
                // If still waiting for input, it's a miss
                if (waitingForInput)
                {
                    Debug.Log($"🎵 ❌ MISSED! No input for '{expectedAction}'");
                    missedHits++;
                    waitingForInput = false;
                    
                    // Advance to next action
                    currentActionIndex++;
                    if (currentActionIndex < gameSequence.Count)
                    {
                        nextActionTime += actionInterval;
                        Debug.Log($"🎵 Next action ({currentActionIndex}): '{gameSequence[currentActionIndex]}' at {nextActionTime:F2}s");
                    }
                }
            }
            
            yield return null; // Wait one frame
        }
        
        // Game finished
        if (currentActionIndex >= gameSequence.Count)
        {
            Debug.Log("🎵 All actions completed!");
            yield return new WaitForSeconds(1f); // Brief pause
            StopGame();
        }
        
        Debug.Log("🎵 BeatTracker ended");
    }
    
    /// <summary>
    /// Tracks visual beats for UI
    /// </summary>
    private IEnumerator VisualBeatTracker()
    {
        Debug.Log("🎵 VisualBeatTracker started");
        
        while (isGameActive) // Continue until game ends, not just until sequence count
        {
            float currentTime = Time.time;
            if (currentTime >= nextBeatTime)
            {
                Debug.Log($"🎵 ⏰ Beat {currentBeatIndex} at {currentTime:F2}s");
                if (rhythmUI != null)
                {
                    rhythmUI.UpdateBeat(currentBeatIndex);
                }
                currentBeatIndex++;
                nextBeatTime += beatInterval;
            }
            yield return null;
        }
        
        Debug.Log("🎵 VisualBeatTracker ended");
    }
    
    /// <summary>
    /// Get current game info for UI
    /// </summary>
    public bool IsGameActive() => isGameActive;
    public float GetCurrentScore() => currentScore;
    public int GetCurrentBeatIndex() => currentBeatIndex;
    public int GetCurrentActionIndex() => currentActionIndex;
    public List<string> GetGameSequence() => gameSequence;
    public float GetNextActionTime() => nextActionTime;
    public bool IsWaitingForInput() => waitingForInput;
    public int GetBeatsPerAction() => beatsPerAction;
} 