using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// Handles the visual UI for the rhythm game including beat indicators and action preview
/// </summary>
public class RhythmGameUI : MonoBehaviour
{
    // UI elements
    private Canvas rhythmCanvas;
    private RectTransform beatIndicator;
    private Text currentActionText;
    private Text upcomingActionsText;
    private Text scoreText;
    private Image beatPulse;
    
    // Beat animation
    private Color beatColor = Color.green;
    private Color actionColor = Color.red;
    private float pulseDuration = 0.05f; // Reduced from 0.1f for faster pulses
    
    private RhythmGameManager rhythmManager;
    private bool isUIActive = false;
    private Coroutine beatPulseCoroutine;
    
    void Start()
    {
        // Auto-find rhythm manager
        rhythmManager = FindObjectOfType<RhythmGameManager>();
        
        // Create UI if it doesn't exist
        if (rhythmCanvas == null)
        {
            CreateRhythmGameUI();
        }
        
        // Hide UI initially
        SetUIActive(false);
    }
    
    void Update()
    {
        if (rhythmManager != null && isUIActive)
        {
            UpdateUI();
        }
    }
    
    /// <summary>
    /// Create the rhythm game UI programmatically
    /// </summary>
    private void CreateRhythmGameUI()
    {
        Debug.Log("🎵 Creating SIMPLE Rhythm Game UI");
        
        // Check for EventSystem
        if (FindObjectOfType<EventSystem>() == null)
        {
            Debug.Log("🎵 No EventSystem found, creating one...");
            GameObject eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<StandaloneInputModule>();
        }
        
        // Create main canvas - MUCH SIMPLER
        GameObject canvasGO = new GameObject("RhythmGameCanvas");
        rhythmCanvas = canvasGO.AddComponent<Canvas>();
        rhythmCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        rhythmCanvas.sortingOrder = 1000; // Very high to ensure it's on top
        
        // NO scaler - use screen pixels directly
        canvasGO.AddComponent<GraphicRaycaster>();
        
        Debug.Log($"🎵 Canvas created with render mode: {rhythmCanvas.renderMode}");
        
        // Create SMALL beat indicator (top-left corner)
        CreateSimpleBeatIndicator();
        
        // Create SIMPLE action text (center)
        CreateSimpleActionText();
        
        // Create upcoming actions text (below center)
        CreateUpcomingActionsText();
        
        // Create SIMPLE score (top-left)
        CreateSimpleScore();
        
        Debug.Log("🎵 SIMPLE Rhythm Game UI created successfully");
    }

    private void CreateSimpleBeatIndicator()
    {
        GameObject indicatorGO = new GameObject("BeatIndicator");
        indicatorGO.transform.SetParent(rhythmCanvas.transform, false);
        
        beatIndicator = indicatorGO.AddComponent<RectTransform>();
        
        // Position in TOP-RIGHT corner - LARGER SIZE
        beatIndicator.anchorMin = new Vector2(1, 1);
        beatIndicator.anchorMax = new Vector2(1, 1);
        beatIndicator.pivot = new Vector2(1, 1);
        beatIndicator.anchoredPosition = new Vector2(-20, -20); // 20px from top-right
        beatIndicator.sizeDelta = new Vector2(80, 80); // 80x80 pixels - bigger
        
        beatPulse = indicatorGO.AddComponent<Image>();
        beatPulse.color = Color.red;
        beatPulse.sprite = CreateSimpleSquareSprite();
        
        Debug.Log("🎵 Beat indicator created: 80x80 at top-right");
    }

    private void CreateSimpleActionText()
    {
        GameObject textGO = new GameObject("CurrentAction");
        textGO.transform.SetParent(rhythmCanvas.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        
        // Position in CENTER of screen - SMALLER SIZE
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = new Vector2(400, 80); // Smaller: 400x80 pixels
        
        currentActionText = textGO.AddComponent<Text>();
        currentActionText.text = "RHYTHM GAME ACTIVE";
        currentActionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        currentActionText.fontSize = 28; // Smaller font
        currentActionText.color = Color.white;
        currentActionText.alignment = TextAnchor.MiddleCenter;
        
        Debug.Log("🎵 Action text created: 400x80 at center");
    }

    private void CreateUpcomingActionsText()
    {
        GameObject textGO = new GameObject("UpcomingActions");
        textGO.transform.SetParent(rhythmCanvas.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        
        // Position below the current action text - SMALLER
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = new Vector2(0, -100); // 100px below center
        textRect.sizeDelta = new Vector2(600, 60); // Wider but shorter: 600x60 pixels
        
        upcomingActionsText = textGO.AddComponent<Text>();
        upcomingActionsText.text = "Upcoming Actions:";
        upcomingActionsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        upcomingActionsText.fontSize = 20; // Smaller font
        upcomingActionsText.color = Color.gray;
        upcomingActionsText.alignment = TextAnchor.MiddleCenter;
        
        Debug.Log("🎵 Upcoming actions text created: 600x60 below center");
    }

    private void CreateSimpleScore()
    {
        GameObject scoreGO = new GameObject("ScoreDisplay");
        scoreGO.transform.SetParent(rhythmCanvas.transform, false);
        
        RectTransform scoreRect = scoreGO.AddComponent<RectTransform>();
        
        // Position in TOP-LEFT corner - SMALLER
        scoreRect.anchorMin = new Vector2(0, 1);
        scoreRect.anchorMax = new Vector2(0, 1);
        scoreRect.pivot = new Vector2(0, 1);
        scoreRect.anchoredPosition = new Vector2(20, -20); // 20px from top-left
        scoreRect.sizeDelta = new Vector2(150, 50); // Smaller: 150x50 pixels
        
        scoreText = scoreGO.AddComponent<Text>();
        scoreText.text = "Score: 0";
        scoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        scoreText.fontSize = 18; // Smaller font
        scoreText.color = Color.yellow;
        scoreText.alignment = TextAnchor.MiddleLeft;
        
        Debug.Log("🎵 Score text created: 150x50 at top-left");
    }

    private Sprite CreateSimpleSquareSprite()
    {
        // Create a simple 1x1 white texture
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }
    
    /// <summary>
    /// Update UI elements each frame
    /// </summary>
    private void UpdateUI()
    {
        if (rhythmManager == null) return;
        
        // Update score
        if (scoreText != null)
        {
            scoreText.text = $"Score: {rhythmManager.GetCurrentScore()}";
        }
        
        // Update current action with countdown and clear instructions
        if (currentActionText != null)
        {
            var sequence = rhythmManager.GetGameSequence();
            int currentIndex = rhythmManager.GetCurrentActionIndex();
            
            if (currentIndex < sequence.Count)
            {
                string currentAction = sequence[currentIndex];
                bool waitingForInput = rhythmManager.IsWaitingForInput();
                float nextActionTime = rhythmManager.GetNextActionTime();
                float timeUntilAction = nextActionTime - Time.time;
                
                if (waitingForInput)
                {
                    // Make it very clear it's time to press the button
                    currentActionText.text = $"🔥 PRESS NOW: {currentAction.ToUpper()} 🔥";
                    currentActionText.color = Color.red;
                    currentActionText.fontSize = 32; // Bigger when urgent
                }
                else if (timeUntilAction > 0)
                {
                    // Show countdown
                    currentActionText.text = $"Get Ready: {currentAction} ({timeUntilAction:F1}s)";
                    currentActionText.color = timeUntilAction <= 1f ? Color.yellow : Color.white;
                    currentActionText.fontSize = 28; // Normal size
                }
                else
                {
                    currentActionText.text = $"Next: {currentAction}";
                    currentActionText.color = Color.white;
                    currentActionText.fontSize = 28;
                }
            }
            else
            {
                currentActionText.text = "GAME COMPLETE!";
                currentActionText.color = Color.green;
                currentActionText.fontSize = 32;
            }
        }
        
        // Update upcoming actions
        if (upcomingActionsText != null)
        {
            var sequence = rhythmManager.GetGameSequence();
            int currentIndex = rhythmManager.GetCurrentActionIndex();
            
            string upcoming = "Next: ";
            int actionsShown = 0;
            for (int i = currentIndex + 1; i < sequence.Count && actionsShown < 3; i++)
            {
                if (actionsShown > 0) upcoming += " → ";
                upcoming += sequence[i];
                actionsShown++;
            }
            
            if (currentIndex + 1 >= sequence.Count)
            {
                upcoming = "No more actions";
            }
            
            upcomingActionsText.text = upcoming;
            upcomingActionsText.color = Color.gray;
        }
    }
    
    /// <summary>
    /// Update beat indicator (called by RhythmGameManager)
    /// </summary>
    public void UpdateBeat(int beatIndex)
    {
        if (rhythmManager == null) return;
        
        // Check if this is an action beat (every 8 beats)
        bool isActionBeat = (beatIndex % rhythmManager.GetBeatsPerAction() == 0);
        
        // Pulse the beat indicator
        PulseBeat(isActionBeat);
        
        if (isActionBeat)
        {
            Debug.Log($"🎵 UI: Action beat {beatIndex}!");
        }
    }
    
    /// <summary>
    /// Pulse the beat indicator
    /// </summary>
    public void PulseBeat(bool isActionBeat = false)
    {
        if (beatPulse != null)
        {
            if (beatPulseCoroutine != null)
            {
                StopCoroutine(beatPulseCoroutine);
            }
            beatPulseCoroutine = StartCoroutine(PulseBeatCoroutine(isActionBeat));
        }
    }
    
    /// <summary>
    /// Beat pulse animation
    /// </summary>
    private System.Collections.IEnumerator PulseBeatCoroutine(bool isActionBeat)
    {
        Color originalColor = isActionBeat ? actionColor : beatColor;
        Vector3 originalScale = Vector3.one;
        Vector3 targetScale = isActionBeat ? Vector3.one * 2.0f : Vector3.one * 1.5f; // Bigger pulse for action beats
        
        beatPulse.color = originalColor;
        
        float elapsed = 0f;
        float duration = isActionBeat ? pulseDuration * 2f : pulseDuration; // Longer pulse for action beats
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            beatIndicator.localScale = Vector3.Lerp(originalScale, targetScale, Mathf.Sin(t * Mathf.PI));
            
            if (isActionBeat)
            {
                // Flash between red and white more dramatically for action beats
                beatPulse.color = Color.Lerp(originalColor, Color.white, Mathf.Sin(t * Mathf.PI * 2)); // Double frequency flash
            }
            else
            {
                beatPulse.color = Color.Lerp(originalColor, Color.white, Mathf.Sin(t * Mathf.PI));
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        beatIndicator.localScale = originalScale;
        beatPulse.color = originalColor;
    }
    
    /// <summary>
    /// Show/hide the UI
    /// </summary>
    public void SetUIActive(bool active)
    {
        Debug.Log($"🎵 SetUIActive({active}) called");
        
        // Create UI if it doesn't exist
        if (rhythmCanvas == null && active)
        {
            Debug.Log("🎵 UI doesn't exist, creating it now...");
            CreateRhythmGameUI();
        }
        
        isUIActive = active;
        if (rhythmCanvas != null)
        {
            rhythmCanvas.gameObject.SetActive(active);
            Debug.Log($"🎵 Canvas active state set to: {active}");
            Debug.Log($"🎵 Canvas GameObject name: {rhythmCanvas.gameObject.name}");
            Debug.Log($"🎵 Canvas is actually active: {rhythmCanvas.gameObject.activeInHierarchy}");
            Debug.Log($"🎵 Canvas enabled: {rhythmCanvas.enabled}");
            Debug.Log($"🎵 Canvas render mode: {rhythmCanvas.renderMode}");
            Debug.Log($"🎵 Canvas sorting order: {rhythmCanvas.sortingOrder}");
            
            // Check child count
            Debug.Log($"🎵 Canvas child count: {rhythmCanvas.transform.childCount}");
            for (int i = 0; i < rhythmCanvas.transform.childCount; i++)
            {
                Transform child = rhythmCanvas.transform.GetChild(i);
                Debug.Log($"🎵 Child {i}: {child.name} (active: {child.gameObject.activeInHierarchy})");
            }
        }
        else
        {
            Debug.LogError("🎵 ❌ Cannot set UI active - canvas is null!");
        }
    }
    
    /// <summary>
    /// Manually create the UI (for testing)
    /// </summary>
    [ContextMenu("Force Create UI")]
    public void ForceCreateUI()
    {
        if (rhythmCanvas == null)
        {
            CreateRhythmGameUI();
        }
        else
        {
            Debug.Log("🎵 UI already exists");
        }
    }
    
    /// <summary>
    /// Test UI activation
    /// </summary>
    [ContextMenu("Test Show UI")]
    public void TestShowUI()
    {
        SetUIActive(true);
    }
    
    /// <summary>
    /// Context menu for testing UI hiding
    /// </summary>
    [ContextMenu("Test Hide UI")]
    public void TestHideUI()
    {
        SetUIActive(false);
        Debug.Log("🎵 UI hidden via context menu");
    }
    
    /// <summary>
    /// Public getters for the rhythm manager
    /// </summary>
    public bool IsUIActive() => isUIActive;
} 