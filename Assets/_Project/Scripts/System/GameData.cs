using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// A plain C# class that holds all the data that needs to be saved.
/// This object is what gets serialized to a file.
/// The [System.Serializable] attribute is essential for Unity's JsonUtility.
/// </summary>
[System.Serializable]
public class GameData
{
    // --- Player Progress ---
    public int fragmentsOfLoveCollected;
    public List<string> unlockedAbilities; // Storing ability names as strings is flexible.

    // --- Player State ---
    // Saving the player's last position is common for "continue" functionality.
    public Vector3 playerPosition;

    /// <summary>
    /// The constructor defines the default values for a brand new game.
    /// This is called when there is no save file to load.
    /// </summary>
    public GameData()
    {
        this.fragmentsOfLoveCollected = 0;
        this.unlockedAbilities = new List<string>();
        // A sensible default starting position. This could be tied to a specific scene object.
        this.playerPosition = Vector3.zero;
    }
}
