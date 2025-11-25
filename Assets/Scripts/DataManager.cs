using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string PlayerName { get; private set; }
    public int Highscore { get; private set; }
    public string HighscoreName { get; private set; }
    public string HighscoreFormatted =>
        Highscore > 0 ? $"Highscore : {HighscoreName} : {Highscore}" : string.Empty;


    private string SaveFilePath => Application.persistentDataPath + "/savefile.json";


    private void Awake()
    {
        // Singleton pattern
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scenes

        LoadFromFile();
    }

    public void SetPlayerName(string name)
    {
        PlayerName = string.IsNullOrEmpty(name) ? "Unknown" : name;
        Debug.Log($"Player name set to: {PlayerName}");
    }

    public void SetHighscore(int score)
    {
        Highscore = score;
        HighscoreName = string.IsNullOrEmpty(PlayerName) ? "Unknown" : PlayerName;
        Debug.Log($"Highscore updated to: {HighscoreName} : {Highscore}");        
    }

    // [System.Serializable] is needed to tell JsonUtility it's a class which can be serialized, which means. It can be transformed to Json format.
    [System.Serializable]
    class SaveData
    {
        public string PlayerName;
        public int Highscore;
        public string HighscoreName;
    }

    public void SaveToFile()
    {
        SaveToFile(PlayerName, Highscore, HighscoreName);
    }

    public void SaveToFile(string playerName, int highscore, string highscoreName)
    {
        SaveData data = new SaveData
        {
            PlayerName = playerName,
            Highscore = highscore,
            HighscoreName = highscoreName
        };

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(SaveFilePath, json);
        
        Debug.Log($"Data saved to file: {playerName}, {highscore}, {highscoreName}");
    }

    public void LoadFromFile()
    {
        if (!File.Exists(SaveFilePath))
        {
            Debug.Log($"File not found: {SaveFilePath}");            
        }
        else
        { 
            string json = File.ReadAllText(SaveFilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            PlayerName = data.PlayerName;
            Highscore = data.Highscore;
            HighscoreName = data.HighscoreName;

            Debug.Log($"Data loaded from file: {PlayerName}, {Highscore}, {HighscoreName}");
        }
    }
}
