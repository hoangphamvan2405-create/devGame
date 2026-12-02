using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class Volume : MonoBehaviour
{
    [SerializeField] private GameObject volumeOnSprite;
    [SerializeField] private GameObject volumeOffSprite;

    bool isVolumeOn = true;
    public void ToggleVolume()
    {
        isVolumeOn = !isVolumeOn;
        AudioListener.volume = isVolumeOn ? 1f : 0f;
        volumeOnSprite.SetActive(isVolumeOn);
        volumeOffSprite.SetActive(!isVolumeOn);
    }

    public void start()
    {
        Time.timeScale = 1f;

        volumeOnSprite.SetActive(isVolumeOn);
        volumeOffSprite.SetActive(!isVolumeOn);
        AudioListener.volume = isVolumeOn ? 1f : 0f;

    }
}
