using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    public void OnGame()
    {
        SceneManager.LoadScene("gamePlay");
    }
    public void MenuScene()
    {
        SceneManager.LoadScene("Start");
    }
}
