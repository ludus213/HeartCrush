using UnityEngine;

/// <summary>
/// Handles the Love Pulse ability, which pacifies nearby enemies.
/// </summary>
public class LovePulse : MonoBehaviour
{
    [Tooltip("The radius of the love pulse effect.")]
    public float pulseRadius = 5f;

    [Tooltip("The duration of the pacified state on enemies.")]
    public float pacifyDuration = 3f;

    [Tooltip("The layer mask for enemies that can be pacified.")]
    public LayerMask enemyLayer;

    /// <summary>
    /// Triggers the pulse, affecting all enemies within the radius.
    /// This can be called from an animation event or player input.
    /// </summary>
    public void TriggerPulse()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, pulseRadius, enemyLayer);
        foreach (var hitCollider in hitColliders)
        {
            // Assumes enemies have an EmotionState component.
            EmotionState enemyState = hitCollider.GetComponent<EmotionState>();
            if (enemyState != null)
            {
                enemyState.Pacify(pacifyDuration);
            }
        }
    }

    // Visualize the pulse radius in the editor for easier setup.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, pulseRadius);
    }
}
