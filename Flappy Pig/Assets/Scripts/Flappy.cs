using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Flappy : MonoBehaviour
{
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float speedRotation = 3f;
    private Rigidbody2D pig;

    private void Awake()
    {
        pig = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        bool tap = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        bool space = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        if (tap || space)
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsGameStarted)
            {
                GameManager.Instance.StartGame();
            }

            pig.linearVelocity = Vector2.up * jumpForce;
            AudioManager.Instance.PlayPigJumpSound();
        }
    }

    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Euler(0, 0, pig.linearVelocity.y * speedRotation);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameManager.Instance.GameOver();
    }
}