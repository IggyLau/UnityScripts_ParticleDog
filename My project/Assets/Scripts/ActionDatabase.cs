using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ScriptableObject database containing all available dog actions
/// Create via: Assets -> Create -> Dog -> ActionDatabase
/// </summary>
[CreateAssetMenu(fileName = "ActionDatabase", menuName = "Dog/ActionDatabase")]
public class ActionDatabase : ScriptableObject
{
    [Header("Action Definitions")]
    public List<DogAction> actions = new List<DogAction>();
    
    /// <summary>
    /// Find an action by name (case-insensitive)
    /// </summary>
    public DogAction GetAction(string actionName)
    {
        if (string.IsNullOrEmpty(actionName))
            return null;
            
        return actions.Find(a => a.actionName.ToLower() == actionName.ToLower());
    }
    
    /// <summary>
    /// Check if an action exists in the database
    /// </summary>
    public bool HasAction(string actionName)
    {
        return GetAction(actionName) != null;
    }
    
    /// <summary>
    /// Get all actions that require a specific state
    /// </summary>
    public List<DogAction> GetActionsForState(DogState state)
    {
        return actions.FindAll(a => a.requiredState == state);
    }
    
    /// <summary>
    /// Create essential dog actions - comprehensive set
    /// </summary>
    [ContextMenu("Create Default Actions")]
    public void CreateDefaultActions()
    {
        actions.Clear();
        
        Debug.Log("ActionDatabase: Creating comprehensive action set...");
        
        // === BASIC STATE ACTIONS ===
        actions.Add(DogAction.CreateStateAction("Sit", DogState.Sit));
        actions.Add(DogAction.CreateStateAction("Lie", DogState.Lie));
        actions.Add(DogAction.CreateStateAction("Walk", DogState.Walk));
        
        // === ANIMATION ACTIONS (Stand State Required) ===
        actions.Add(DogAction.CreateAnimationAction("Jump", DogState.Stand, "Jump", 1.2f)); // Reduced from 2.5f
        actions.Add(DogAction.CreateAnimationAction("Eat", DogState.Stand, "Eat", 1.5f)); // Reduced from 3f
        actions.Add(DogAction.CreateAnimationAction("Bark", DogState.Stand, "Bark", 1.5f)); // Reduced from 3f
        actions.Add(DogAction.CreateAnimationAction("Roll", DogState.Stand, "Roll", 2.0f)); // Reduced from 4f
        actions.Add(DogAction.CreateAnimationAction("ChaseTail", DogState.Stand, "ChaseTail", 2.5f)); // Reduced from 5f
        actions.Add(DogAction.CreateAnimationAction("JumpAndPaw", DogState.Stand, "JumpAndPaw", 1.5f)); // Reduced from 3f
        actions.Add(DogAction.CreateAnimationAction("PawUp", DogState.Stand, "PawUp", 1.2f)); // Reduced from 2.5f
        
        // === ANIMATION ACTIONS (Sit State Required) ===
        actions.Add(DogAction.CreateAnimationAction("LickPaw", DogState.Sit, "LickPaw", 1.5f)); // Reduced from 3f
        
        // === ANIMATION ACTIONS (Lie State Required) ===
        actions.Add(DogAction.CreateAnimationAction("PlayDead", DogState.Lie, "PlayDead", 2.0f)); // Reduced from 4f
        
        // === ROTATION ACTIONS ===
        actions.Add(DogAction.CreateVectorAction("TurnLeft", -90f, 1.0f)); // Reduced from 2f
        actions.Add(DogAction.CreateVectorAction("TurnRight", 90f, 1.0f)); // Reduced from 2f
        actions.Add(DogAction.CreateVectorAction("TurnAround", 180f, 1.5f)); // Reduced from 3f
        
        Debug.Log($"ActionDatabase: Created {actions.Count} actions:");
        foreach (var action in actions)
        {
            Debug.Log($"  - {action.actionName} ({action.executionType}, requires {action.requiredState})");
        }
    }
    
    void OnValidate()
    {
        // Auto-create default actions if list is empty
        if (actions.Count == 0)
        {
            CreateDefaultActions();
        }
    }
} 