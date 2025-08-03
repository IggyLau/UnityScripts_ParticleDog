using UnityEngine;
using System.Collections;
using System;

/// <summary>
/// Handles all animation playback for the dog including transitions, idles, and actions
/// </summary>
public class AnimationController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Animator animator;
    
    [Header("Animation State Names")]
    [SerializeField] private string standIdleAnimation = "StandIdle";
    [SerializeField] private string sitIdleAnimation = "SitIdle";
    [SerializeField] private string lieIdleAnimation = "LieIdle";
    [SerializeField] private string walkAnimation = "Walk";
    
    private bool isPlayingAction = false;
    private string currentAnimation = "";
    private Action onAnimationComplete;
    
    void Start()
    {
        // Auto-find animator if not assigned
        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogError("AnimationController: No Animator component found!");
            }
        }
    }
    
    /// <summary>
    /// Play an action animation and wait for completion with callback
    /// </summary>
    public IEnumerator PlayActionAnimation(string animationName, float duration, Action onComplete = null)
    {
        if (animator == null)
        {
            Debug.LogError("❌ PlayActionAnimation: Animator is null!");
            yield break;
        }
        
        if (isPlayingAction)
        {
            Debug.LogWarning($"⚠️ PlayActionAnimation: Already playing '{currentAnimation}', skipping '{animationName}'");
            yield break;
        }
        
        // Get actual clip duration
        float actualDuration = GetAnimationDuration(animationName);
        if (actualDuration > 0)
        {
            duration = actualDuration + 0.1f; // Reduced buffer from 0.2f to 0.1f
            Debug.Log($"AnimationController: Using actual clip duration {actualDuration:F2}s + 0.1s buffer = {duration:F2}s for '{animationName}'");
        }
        else
        {
            Debug.LogWarning($"AnimationController: Could not find clip '{animationName}', using fallback duration {duration:F2}s");
            duration = Mathf.Max(duration, 1.0f) + 0.1f; // Reduced fallback minimum and buffer
            Debug.Log($"AnimationController: Using fallback duration with buffer = {duration:F2}s for '{animationName}'");
        }
        
        Debug.Log($"AnimationController: Playing animation '{animationName}' for {duration:F2} seconds");
        
        isPlayingAction = true;
        currentAnimation = animationName;
        
        animator.Play(animationName);
        
        yield return new WaitForSeconds(duration);
        
        isPlayingAction = false;
        currentAnimation = null;
        
        Debug.Log($"AnimationController: Animation '{animationName}' completed");
        
        onComplete?.Invoke();
    }
    
    /// <summary>
    /// Play a transition animation between states
    /// </summary>
    public IEnumerator PlayTransitionAnimation(DogState fromState, DogState toState)
    {
        if (animator == null) 
        {
            Debug.LogError("❌ PlayTransitionAnimation: Animator is null!");
            yield break;
        }
        
        Debug.Log($"🎬 PlayTransitionAnimation: {fromState} → {toState}");
        
        string transitionName = GetTransitionAnimationName(fromState, toState);
        Debug.Log($"🎭 PlayTransitionAnimation: Transition name calculated as '{transitionName}'");
        
        if (!string.IsNullOrEmpty(transitionName))
        {
            // Wait for any current action to complete
            Debug.Log($"⏳ PlayTransitionAnimation: Waiting for current action to complete (isPlayingAction: {isPlayingAction})");
            yield return new WaitUntil(() => !isPlayingAction);
            Debug.Log($"✅ PlayTransitionAnimation: Ready to play transition");
            
            Debug.Log($"🎬 PlayTransitionAnimation: Playing '{transitionName}'");
            animator.Play(transitionName);
            
            // Much faster transition - reduced from 1.2s to 0.6s
            float transitionDuration = 0.6f; // 0.5s + 0.1s buffer
            Debug.Log($"⏳ PlayTransitionAnimation: Waiting {transitionDuration}s for transition to complete (includes 0.1s buffer)");
            yield return new WaitForSeconds(transitionDuration);
            Debug.Log($"✅ PlayTransitionAnimation: Transition '{transitionName}' completed");
        }
        else
        {
            Debug.LogWarning($"⚠️ PlayTransitionAnimation: No transition animation found for {fromState} → {toState}");
        }
    }
    
    /// <summary>
    /// Start playing the idle animation for a specific state
    /// </summary>
    public void PlayIdleAnimation(DogState state)
    {
        if (animator == null)
        {
            Debug.LogError("❌ PlayIdleAnimation: Animator is null!");
            return;
        }
        
        if (isPlayingAction)
        {
            Debug.Log($"⏳ PlayIdleAnimation: Skipping idle for {state} - currently playing action '{currentAnimation}'");
            return;
        }
        
        string idleAnimation = GetIdleAnimationName(state);
        Debug.Log($"🎭 PlayIdleAnimation: For state {state}, using idle animation '{idleAnimation}'");
        
        // Special debugging for LieIdle
        if (idleAnimation == "LieIdle")
        {
            Debug.Log($"🛏️ LIEIDLE ANIMATION REQUESTED!");
            Debug.Log($"🛏️ Current animation: '{currentAnimation}'");
            Debug.Log($"🛏️ Animator exists: {animator != null}");
            Debug.Log($"🛏️ Is playing action: {isPlayingAction}");
        }
        
        if (!string.IsNullOrEmpty(idleAnimation) && currentAnimation != idleAnimation)
        {
            Debug.Log($"🎬 PlayIdleAnimation: Playing '{idleAnimation}' for {state} state");
            animator.Play(idleAnimation);
            currentAnimation = idleAnimation;
            Debug.Log($"✅ PlayIdleAnimation: Now playing '{idleAnimation}'");
            
            // Special confirmation for LieIdle
            if (idleAnimation == "LieIdle")
            {
                Debug.Log($"🛏️ ✅ LIEIDLE ANIMATION STARTED SUCCESSFULLY!");
            }
        }
        else if (currentAnimation == idleAnimation)
        {
            Debug.Log($"⏩ PlayIdleAnimation: Already playing '{idleAnimation}' for {state}");
        }
        else
        {
            Debug.LogWarning($"⚠️ PlayIdleAnimation: No idle animation found for state {state}");
        }
    }
    
    /// <summary>
    /// Get the appropriate idle animation name for a state
    /// </summary>
    private string GetIdleAnimationName(DogState state)
    {
        switch (state)
        {
            case DogState.Stand:
                return standIdleAnimation;
            case DogState.Sit:
                return sitIdleAnimation;
            case DogState.Lie:
                return lieIdleAnimation;
            case DogState.Walk:
                return walkAnimation;
            default:
                return standIdleAnimation;
        }
    }
    
    /// <summary>
    /// Get the transition animation name between two states
    /// </summary>
    private string GetTransitionAnimationName(DogState fromState, DogState toState)
    {
        // Build transition name like "Stand_To_Sit"
        string transitionName = $"{fromState}_To_{toState}";
        
        Debug.Log($"🎭 GetTransitionAnimationName: Built transition name '{transitionName}'");
        
        return transitionName;
    }
    
    /// <summary>
    /// Check if currently playing an action animation
    /// </summary>
    public bool IsPlayingAction()
    {
        return isPlayingAction;
    }
    
    /// <summary>
    /// Get the currently playing animation name
    /// </summary>
    public string GetCurrentAnimation()
    {
        return currentAnimation;
    }
    
    /// <summary>
    /// Force stop current animation and return to idle
    /// </summary>
    public void StopCurrentAction()
    {
        isPlayingAction = false;
        currentAnimation = "";
        onAnimationComplete = null;
    }
    
    /// <summary>
    /// Get the actual duration of an animation clip
    /// </summary>
    private float GetAnimationDuration(string animationName)
    {
        if (animator == null)
        {
            Debug.LogWarning("GetAnimationDuration: Animator is null");
            return 0f;
        }
        
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogWarning("GetAnimationDuration: RuntimeAnimatorController is null");
            return 0f;
        }
        
        Debug.Log($"GetAnimationDuration: Looking for clip '{animationName}'");
        Debug.Log($"GetAnimationDuration: Found {animator.runtimeAnimatorController.animationClips.Length} clips in controller");
        
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            Debug.Log($"GetAnimationDuration: Checking clip '{clip.name}' (length: {clip.length:F2}s)");
            if (clip.name == animationName)
            {
                Debug.Log($"GetAnimationDuration: Found matching clip '{animationName}' with length {clip.length:F2}s");
                return clip.length;
            }
        }
        
        Debug.LogWarning($"GetAnimationDuration: Clip '{animationName}' not found in {animator.runtimeAnimatorController.animationClips.Length} available clips");
        return 0f; // Clip not found
    }
} 