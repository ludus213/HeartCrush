using UnityEngine;

/// <summary>
/// Attach this component to objects that can be broken by the player's dash.
/// </summary>
public class DashBreakable : MonoBehaviour
{
    [Tooltip("Optional: Particle effect to instantiate when the object is broken.")]
    public GameObject breakEffect;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the colliding object is the player.
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        // Check if the player exists and is currently in the dashing state.
        if (player != null && player.IsDashing)
        {
            Break();
        }
    }

    /// <summary>
    /// Destroys the object and plays an optional effect.
    /// </summary>
    public void Break()
    {
        if (breakEffect != null)
        {
            Instantiate(breakEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
