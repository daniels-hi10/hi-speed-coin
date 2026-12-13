using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverButtons : MonoBehaviour
{
    public TextMeshProUGUI ScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        ScoreText.text = "Highscore: " + Player.Score;
    }

    // Update is called once per frame
    public void Restart()
    {
        SceneManager.LoadScene("Action");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
