using UnityEngine;

/// <summary>
/// A collectible "Fragment of Love" that the player can pick up.
/// Requires a 2D collider set to be a trigger.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class FragmentOfLove : MonoBehaviour
{
    [Tooltip("Optional: Particle effect to instantiate on collection.")]
    public GameObject collectionEffect;

    private void Awake()
    {
        // Ensure the collider is set to be a trigger.
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // It's good practice to check for the player's tag.
        // Ensure your player GameObject is tagged "Player".
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        // Notify the SaveManager that a fragment has been collected.
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.AddLoveFragment(1);
        }
        else
        {
            Debug.LogWarning("SaveManager instance not found. Fragment collection will not be saved.");
        }

        // Play a visual effect if one is assigned.
        if (collectionEffect != null)
        {
            Instantiate(collectionEffect, transform.position, Quaternion.identity);
        }

        // Remove the collectible from the game world.
        Destroy(gameObject);
    }
}
