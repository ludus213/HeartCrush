using UnityEngine;
using System.Collections;

/// <summary>
/// Manages the emotional state of an NPC or enemy.
/// Reacts to abilities like the Love Pulse.
/// </summary>
public class EmotionState : MonoBehaviour
{
    public enum Emotion { Hostile, Calm, Friendly }

    [Tooltip("The default emotional state of this character.")]
    [SerializeField] private Emotion defaultState = Emotion.Hostile;

    [Tooltip("The current emotional state of this character.")]
    [SerializeField] private Emotion currentState;

    public Emotion CurrentState => currentState;

    private Coroutine pacifyCoroutine;

    private void Awake()
    {
        currentState = defaultState;
    }

    /// <summary>
    /// Temporarily sets the character's state to Calm.
    /// If already in a pacify routine, it will be reset.
    /// </summary>
    /// <param name="duration">How long the pacified state should last.</param>
    public void Pacify(float duration)
    {
        if (pacifyCoroutine != null)
        {
            StopCoroutine(pacifyCoroutine);
        }
        pacifyCoroutine = StartCoroutine(PacifyRoutine(duration));
    }

    private IEnumerator PacifyRoutine(float duration)
    {
        currentState = Emotion.Calm;
        // In a real game, this would trigger changes in AI behavior, animation, etc.
        Debug.Log(gameObject.name + " has been pacified for " + duration + " seconds.");

        yield return new WaitForSeconds(duration);

        // Revert to the default state after the duration ends.
        currentState = defaultState;
        Debug.Log(gameObject.name + " is no longer pacified.");
        pacifyCoroutine = null;
    }

    /// <summary>
    /// A simple helper method to check if the character is hostile.
    /// This would be used by other scripts, like an AI controller.
    /// </summary>
    public bool IsHostile()
    {
        return currentState == Emotion.Hostile;
    }
}
