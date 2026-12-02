using UnityEngine;

public class GetPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(1);
            AudioManager.Instance.GetPointSound();
        }
    }

}
