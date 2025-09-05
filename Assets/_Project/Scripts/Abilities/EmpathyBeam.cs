using UnityEngine;

/// <summary>
/// Handles the Empathy Beam ability, which can reveal hidden paths or objects.
/// </summary>
public class EmpathyBeam : MonoBehaviour
{
    [Tooltip("The maximum distance the empathy beam can reach.")]
    public float beamDistance = 10f;

    [Tooltip("The layer mask for objects that can be revealed by the beam.")]
    public LayerMask revealableLayer;

    /// <summary>
    /// Fires the beam. This is a placeholder for the full reveal logic.
    /// In a full implementation, this might interact with a shader or an interface.
    /// </summary>
    public void FireBeam()
    {
        Debug.Log("Empathy Beam fired!");

        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, beamDistance, revealableLayer);

        if (hit.collider != null)
        {
            // Example: Trigger an interface method on the revealed object.
            // IRevealable revealable = hit.collider.GetComponent<IRevealable>();
            // if (revealable != null) { revealable.Reveal(); }
            Debug.Log("Revealed: " + hit.collider.name);
        }
    }

    // Visualize the beam's range in the editor.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + (transform.right * beamDistance));
    }
}

/// <summary>
/// Example interface for objects that can be revealed by the Empathy Beam.
/// </summary>
public interface IRevealable
{
    void Reveal();
}
