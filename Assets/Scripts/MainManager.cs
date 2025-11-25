using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    [SerializeField] private Brick brickPrefab;
    [SerializeField] private int lineCount = 6;
    [SerializeField] private Rigidbody ball;
    [SerializeField] private Text highscoreText;
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverText;

    private bool m_Started = false;
    private int m_Points;

    private bool m_GameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        DisplayHighscore();

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < lineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(brickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                ball.transform.SetParent(null);
                ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                // load menu scene
                SceneManager.LoadScene(0);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        scoreText.text = $"Score : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        gameOverText.SetActive(true);
        UpdateHighscore();
    }

    // --- highscore ---

    public void UpdateHighscore()
    {
        if (DataManager.Instance == null)
        {
            Debug.LogError($"DataManager.Instance not avaible!");
            return;
        }

        if (DataManager.Instance.Highscore < m_Points)
        {
            DataManager.Instance.SetHighscore(m_Points);
            DisplayHighscore();
        }
    }

    private void DisplayHighscore()
    {
        if (DataManager.Instance == null) return;
        highscoreText.text = DataManager.Instance.HighscoreFormatted;
        
    }
}
