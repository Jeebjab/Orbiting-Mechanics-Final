using UnityEngine;
using UnityEngine.SceneManagement; // Required for loading scenes

public class GameOverManager : MonoBehaviour
{
    [Header("Scene Names")]
    [Tooltip("The exact name of your main game scene")]
    public string gameSceneName = "Main Scene"; // <-- IMPORTANT: Change this if your scene is named differently!

    /// <summary>
    /// This public function will be called by the Play Again button.
    /// </summary>
    public void PlayAgain()
    {
        // Loads your main game scene again
        SceneManager.LoadScene(gameSceneName);
    }

}