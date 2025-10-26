using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Elements")]
    [Tooltip("Drag your TextMeshPro Score Text object here")]
    public TextMeshProUGUI scoreText;

    private int currentScore = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
           
        }
        
    }

    void Start()
    {
        
        UpdateScoreDisplay();
    }


    public void AddScore(int scoreToAdd)
    {
        currentScore += scoreToAdd;
        UpdateScoreDisplay();
    }


    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
        else
        {
            Debug.LogWarning("GameManager is missing a reference to the Score Text UI!");
        }
    }
}