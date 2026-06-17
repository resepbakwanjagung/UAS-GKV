using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
public class playerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    public float jumpForce = 5f;
    public float deathY = -5.5f;
    private int score = 0;

    public TMP_Text scoreTxt;

    private bool isDead = false;

    void Start()
    {
        GameManager.EnsureInstance();
        AudioManager.EnsureInstance();
        rb = GetComponent<Rigidbody2D>();
        NeonVisuals.AddPlayerTrail(gameObject);
        UpdateScoreText();
    }

    void Update()
    {
        if (isDead)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                GameManager.Instance.RestartGame();
            }

            return;
        }

        if (transform.position.y <= deathY)
        {
            Mati();
            return;
        }

        if (IsJumpPressed())
        {
            rb.linearVelocity = Vector2.up * jumpForce;
            transform.rotation = Quaternion.Euler(0, 0, 25f);
            AudioManager.Play(AudioManager.SFX.Jump);
        }

        if (rb.linearVelocity.y < -1f)
        {
            transform.rotation = Quaternion.Euler(0, 0, -20f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("point"))
        {
            score++;
            UpdateScoreText();
            NeonVisuals.ScoreFlash();
            AudioManager.Play(AudioManager.SFX.Score);
            collision.enabled = false;
        }

        if (collision.CompareTag("pipa"))
        {
            Mati();
        }

        if (IsGround(collision.gameObject))
        {
            Mati();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            Mati();
        }
    }

    void Mati()
    {
        if (isDead) return;

        isDead = true;
        NeonVisuals.DeathShake();
        AudioManager.Play(AudioManager.SFX.Death);
        GameManager.ShowGameOver(score);

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = Mathf.Max(rb.gravityScale, 3f);

        // Tunda suara game over agar tidak overlap dengan death sound
        Invoke(nameof(PlayGameOverSound), 0.38f);

        Debug.Log("GAME OVER");
    }

    void PlayGameOverSound()
    {
        AudioManager.Play(AudioManager.SFX.GameOver);
    }

    bool IsJumpPressed()
    {
        bool mousePressed = Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;
        bool keyboardPressed = Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame;
        bool touchPressed = Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame;

        return mousePressed || keyboardPressed || touchPressed;
    }

    void UpdateScoreText()
    {
        if (scoreTxt != null)
        {
            scoreTxt.text = "Score : " + score;
        }
    }

    bool IsGround(GameObject objectHit)
    {
        if (objectHit.CompareTag("ground"))
        {
            return true;
        }

        string objectName = objectHit.name.ToLowerInvariant();
        return objectName.Contains("ground") ||
            objectName.Contains("tanah") ||
            objectName.Contains("rumput");
    }
}
