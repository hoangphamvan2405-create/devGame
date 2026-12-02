using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameOverScene : MonoBehaviour
{
    [SerializeField] private TMP_Text currentScore;
    [SerializeField] private TMP_Text highScore;
    public void OnEnable()
    {
        currentScore.text = PlayerPrefs.GetInt("Score", 0).ToString();
        if (PlayerPrefs.GetInt("Score", 0) > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", PlayerPrefs.GetInt("Score"));
        }
        highScore.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
    }
}
