using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;

    public bool IsGameStarted { get; private set; }
    public bool IsGameOver { get; private set; }

    public int score;
    public int Score => score;
    public void Awake()
    {
        Instance = this;
        IsGameStarted = false;
        IsGameOver = false;
        Time.timeScale = 0f;
        UpdateUI();
    }
    public void StartGame()
    {
        if (IsGameStarted || IsGameOver) return;
        IsGameStarted = true;
        Time.timeScale = 1f;
    }
    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
        PlayerPrefs.SetInt("Score", score);
        PlayerPrefs.Save();
    }
    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        if (score > highScore)
        {
            highScore = score;
        }
        PlayerPrefs.SetInt("HighScore", score);
        PlayerPrefs.Save();
        UpdateUI();

    }
    private void UpdateUI()
    {
        scoreText.text = score.ToString();
    }

}
