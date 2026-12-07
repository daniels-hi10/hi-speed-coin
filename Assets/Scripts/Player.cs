using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class Player : MonoBehaviour
{
    public static float Speed;
    public static int Score;
    public static float Life;

    public Rigidbody2D rb;
    public TextMeshPro scoreText;
    public TextMeshPro lifeTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Speed = 35;
        Score = 0;
        Life = 16;

        rb = GetComponent<Rigidbody2D>();
        scoreText.text = "Score: " + Score;
        lifeTimer.text = "" + (int)Life;
    }

    // Update is called once per frame
    void Update()
    {
        KeyboardControl();
        TimerCountdown();
    }
    
    public void KeyboardControl()
    {
        Vector2 vel = Vector2.zero;

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            vel.x = Speed;
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            vel.x = -Speed;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            vel.y = Speed;
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            vel.y = -Speed;
        }

        rb.linearVelocity = vel;
    }

    public void TimerCountdown()
    {
        Life -= Time.deltaTime;
        lifeTimer.text = "" + (int)Life;
        if (Life <= 1) // if timer reaches 0, despawns and game over
        {
            SceneManager.LoadScene("GameOver");
        }
    }
    
    public void UpScore() // score tracker
    {
        scoreText.text = "Score: " + Score;
    }

    /* private void OnTriggerEnter(Collider other)
    {
        Coin coin = other.gameObject.GetComponent<Coin>();
        if (coin = null) return;
        coin.
        /* Coin coin = other.gameObject.GetComponent<Coin>(); // +1 point upon collecting
        if (coin != null)
        {
            coin.GetBumped();
            Score++;
            UpScore();
        }

        Anticoin anticoin = other.gameObject.GetComponent<Anticoin>(); // -1 point upon collecting
        if (anticoin != null)
        {
            anticoin.GetBumped();
            Score--;
            UpScore();
        }
    } */
}
