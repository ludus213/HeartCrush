using UnityEngine;
using System.IO;

/// <summary>
/// A singleton manager responsible for saving and loading game data using JSON.
/// It persists across scene loads.
/// </summary>
public class SaveManager : MonoBehaviour
{
    // Singleton instance. Provides a global point of access.
    public static SaveManager Instance { get; private set; }

    public GameData gameData;
    private string saveFilePath;

    private void Awake()
    {
        // --- Singleton Pattern Implementation ---
        if (Instance == null)
        {
            Instance = this;
            // Don't destroy this object when a new scene loads.
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If another instance already exists, destroy this one.
            Destroy(gameObject);
            return;
        }

        // Define the path for the save file. Application.persistentDataPath is the
        // recommended location for user-specific data that should persist.
        saveFilePath = Path.Combine(Application.persistentDataPath, "gamedata.json");

        // Load the game data as soon as the manager is initialized.
        LoadGame();
    }

    /// <summary>
    /// Loads game data from the JSON file. If no file exists, creates new data.
    /// </summary>
    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            gameData = JsonUtility.FromJson<GameData>(json);
            Debug.Log("Save data loaded from: " + saveFilePath);
        }
        else
        {
            Debug.Log("No save file found. Creating a new GameData object.");
            gameData = new GameData();
        }
    }

    /// <summary>
    /// Saves the current state of gameData to the JSON file.
    /// </summary>
    public void SaveGame()
    {
        string json = JsonUtility.ToJson(gameData, true); // 'true' for pretty printing the JSON
        File.WriteAllText(saveFilePath, json);
        Debug.Log("Game data saved to: " + saveFilePath);
    }

    // --- Example Methods for other scripts to call ---

    public void AddLoveFragment(int amount = 1)
    {
        gameData.fragmentsOfLoveCollected += amount;
        // Decide on your save strategy. Auto-saving on every change is one option.
        // Another is to only save at specific checkpoints.
        SaveGame();
    }

    public void UnlockAbility(string abilityID)
    {
        if (!gameData.unlockedAbilities.Contains(abilityID))
        {
            gameData.unlockedAbilities.Add(abilityID);
            SaveGame();
        }
    }
}
