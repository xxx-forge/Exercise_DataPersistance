using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

// Sets the script to be executed later than all default scripts
// This is helpful for UI, since other things may need to be initialized before setting the UI
[DefaultExecutionOrder(1000)]
public class MenuUIHandler : MonoBehaviour
{
    [SerializeField] private Text highscoreText;
    [SerializeField] private InputField nameInputField;
    
    private void Start()
    {
        if (nameInputField != null && !string.IsNullOrEmpty(DataManager.Instance.PlayerName))
            nameInputField.text = DataManager.Instance.PlayerName;

        nameInputField.onEndEdit.AddListener(_ => ReadPlayerName());

        DisplayHighscore();        
    }

    public void StartNew()
    {
        SceneManager.LoadScene(1);
    }


    public void Exit()
    {
        DataManager.Instance.SaveToFile();

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit(); // original code to quit Unity player
#endif
    }

    private void DisplayHighscore()
    {
        if (highscoreText == null) return;
        highscoreText.text = DataManager.Instance.HighscoreFormatted;        
    }

    private void ReadPlayerName()
    {
        string name = nameInputField.text;
        name = string.IsNullOrEmpty(name) ? "Unknown" : name;
        DataManager.Instance.SetPlayerName(name);
    }
}
