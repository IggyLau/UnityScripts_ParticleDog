using UnityEngine;

/// <summary>
/// Simple dog controller - now primarily used by the new AnimationController
/// Kept for backward compatibility and basic animation functions
/// </summary>
public class SimpleDogController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Animator animator;
    
    [Header("Animation Names")]
    [SerializeField] private string walkAnimation = "Walk";
    
    [Header("Rotation Settings")]
    [SerializeField] private float leftRotation = -90f;
    [SerializeField] private float rightRotation = 90f;
    
    private bool isWalking = false;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Turn left and start walking - used by legacy systems
    /// </summary>
    public void TurnLeftAndWalk()
    {
        transform.rotation = Quaternion.Euler(0, leftRotation, 0);
        PlayWalkAnimation();
    }

    /// <summary>
    /// Turn right and start walking - used by legacy systems
    /// </summary>
    public void TurnRightAndWalk()
    {
        transform.rotation = Quaternion.Euler(0, rightRotation, 0);
        PlayWalkAnimation();
    }

    /// <summary>
    /// Play walk animation
    /// </summary>
    private void PlayWalkAnimation()
    {
        if (animator != null)
        {
            animator.Play(walkAnimation);
            isWalking = true;
        }
    }

    /// <summary>
    /// Generic method to play any animation by name - used by legacy systems
    /// </summary>
    public void PlayAnimation(string animationName)
    {
        if (animator != null)
        {
            // Reset to forward for non-walking actions (180° to face camera)
            transform.rotation = Quaternion.Euler(0, 180, 0);
            animator.Play(animationName);
            isWalking = false;
        }
        else
        {
            Debug.LogError($"Animator is null! Cannot play animation: {animationName}");
        }
    }

    /// <summary>
    /// Check if dog is currently walking
    /// </summary>
    public bool IsWalking()
    {
        return isWalking;
    }

    /// <summary>
    /// Get the animator component (used by new AnimationController)
    /// </summary>
    public Animator GetAnimator()
    {
        return animator;
    }
} 