using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // TextMeshPro UI를 쓰기 위해 추가!

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public TextMeshProUGUI scoreText; // 점수 UI 연결용
    private int score = 0;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        UpdateScoreUI();
    }

    void Update()
    {
        float x = 0f;
        float y = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        }

        moveInput = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    // Is Trigger가 체크된 콜라이더에 닿았을 때 자동 실행!
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.StartsWith("Coin"))
        {
            score += 10;
            UpdateScoreUI();
            Destroy(other.gameObject); // 코인 삭제!
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}