using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("References")]
    public PlayerController player;
    public TMP_Text healthText;
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public TMP_Text gameOverScoreText;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (player != null && healthText != null)
        {
            string hearts = "";
            for (int i = 0; i < player.currentHealth; i++)
                hearts += "<color=red>♥</color> ";
            for (int i = player.currentHealth; i < player.maxHealth; i++)
                hearts += "<color=#555>♡</color> ";
            healthText.text = hearts;
        }

        if (scoreText != null && GameManager.Instance != null)
        {
            scoreText.text = "Score: " + GameManager.Instance.score;
        }

        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
            if (gameOverScoreText != null)
                gameOverScoreText.text = "Score: " + GameManager.Instance.score;
        }
    }

    public void OnRestartButton()
    {
        GameManager.Instance?.Restart();
    }
}