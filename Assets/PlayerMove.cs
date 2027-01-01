using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // 씬 재시작(Restart)을 위해 추가!
using TMPro;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public TextMeshProUGUI scoreText;
    public GameObject startPanel;     // 시작 화면 패널
    public GameObject gameOverPanel;  // 게임오버 화면 패널
    private bool isStarted = false;   // 게임 시작 여부
    public TextMeshProUGUI timeText; // 생존 시간 UI 연결용
    private float surviveTime = 0f;  // 버틴 시간
    public TextMeshProUGUI bestScoreText; // 최고 점수 UI
    public TextMeshProUGUI bestTimeText;  // 최고 생존 시간 UI
    public AudioSource audioSource; // 스피커 역할
    public AudioClip coinSound;     // 코인 먹는 소리
    public AudioClip gameOverSound; // 게임오버 소리

    private int score = 0;
    private bool isGameOver = false;  // 게임오버 상태 체크용

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 0f; // 처음 시작할 땐 일시정지!
        if (startPanel != null) startPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateScoreUI();
    }

    void Update()
    {
        if (!isStarted || isGameOver) return; // 시작을 안 하거나 게임오버면 키보드 입력 무시

        surviveTime += Time.deltaTime;
        if (timeText != null)
        {
            // F1: 소수점 첫째 자리까지만 깔끔하게 표시! (예: Time: 12.4s)
            timeText.text = "Time: " + surviveTime.ToString("F1") + "s";
        }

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
        if (isGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.StartsWith("Coin"))
        {
            score += 10;
            UpdateScoreUI();
            Destroy(other.gameObject);
        }
        if (audioSource != null && coinSound != null)
        {
            audioSource.PlayOneShot(coinSound);
        }
    }

    // Is Trigger가 꺼진 일반 충돌(Enemy)을 감지!
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.StartsWith("Enemy"))
        {
            GameOver();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        if (audioSource != null && gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }

        // 1. 저장된 최고 기록 불러오기 (없으면 기본값 0)
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);

        // 2. 이번 기록이 더 높으면 갱신하고 저장!
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
        }
        if (surviveTime > bestTime)
        {
            bestTime = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestTime);
        }
        PlayerPrefs.Save(); // 디스크에 확실히 저장

        // 3. UI 텍스트 업데이트
        if (bestScoreText != null) bestScoreText.text = "Best Score: " + bestScore;
        if (bestTimeText != null) bestTimeText.text = "Best Time: " + bestTime.ToString("F1") + "s";

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    // PLAY 버튼에 연결할 시작 함수
    public void StartGame()
    {
        isStarted = true;
        Time.timeScale = 1f;
        if (startPanel != null) startPanel.SetActive(false);
    }

    // 버튼에 연결할 재시작 함수 (public이어야 버튼에서 보임!)
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit(); // 빌드된 게임(.exe) 종료
    }
}