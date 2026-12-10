using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameHUDView : MonoBehaviour
{
    [Header("Score")]
    [SerializeField] private Text scoreText;

    [Header("Game Over Panel")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text gameOverText;
    [SerializeField] private Text finalScoreText;


    private void Awake()
    {
        gameOverPanel.SetActive(false);

    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Очки: " + score;
    }

    public void ShowMessage(string message)
    {
        gameOverText.text = message;
        gameOverPanel.SetActive(true);
    }

    public void ShowGameOver(int score)
    {
        gameOverText.text = "ВЫ ПРОИГРАЛИ";
        finalScoreText.text = "Набрано очков: " + score;

        gameOverPanel.SetActive(true);
    }

    public void ShowVictory(int score)
    {
        gameOverText.text = "ВЫ ПОБЕДИЛИ!";
        finalScoreText.text = "Набрано очков: " + score;

        gameOverPanel.SetActive(true);
    }


}