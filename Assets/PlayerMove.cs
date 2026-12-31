using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        // 내 오브젝트(Player)에 붙어있는 Rigidbody2D 부품을 가져옴
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 키보드 입력은 매 프레임(Update)에서 받는 게 반응이 제일 빠름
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
        // 실제 물리 이동은 일정한 간격으로 실행되는 FixedUpdate에서 처리!
        rb.linearVelocity = moveInput * moveSpeed;
    }
}