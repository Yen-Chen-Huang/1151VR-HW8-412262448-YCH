using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("移動與跳躍設定")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;

    [Header("動畫與畫面邊界設定")]
    public float walkAnimSpeedDivisor = 2.0f;
    public float fallResetY = -10f;
    public string gameSceneName = "GameScene";

    [Header("場景切換設定")]
    public string clearSceneName = "ClearScene";
    public string finishTag = "Finish";

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private bool jumpPressed;
    private bool isSceneLoaded;
    private readonly HashSet<Collider2D> groundContacts = new HashSet<Collider2D>();

    private bool IsGrounded => groundContacts.Count > 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // 搭配 PlayerInput（Behavior: Send Messages）
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpPressed = true;
        }
    }

    void Update()
    {
        float x = moveInput.x;

        // 依左右方向翻轉角色
        if (x > 0.01f)
            transform.localScale = new Vector3(1f, transform.localScale.y, transform.localScale.z);
        else if (x < -0.01f)
            transform.localScale = new Vector3(-1f, transform.localScale.y, transform.localScale.z);

        // 落地才結束跳躍狀態，避免在空中切回走路
        if (anim != null)
        {
            bool isMoving = Mathf.Abs(x) > 0.01f;
            anim.SetBool("isMoving", isMoving);
            anim.SetBool("isJumping", !IsGrounded);

            float speedX = Mathf.Abs(x) * moveSpeed;
            anim.speed = isMoving
                ? Mathf.Max(0.5f, speedX / walkAnimSpeedDivisor)
                : 1f;
        }

        // 跑出畫面就重新開始
        if (!isSceneLoaded && transform.position.y < fallResetY)
        {
            isSceneLoaded = true;
            SceneManager.LoadScene(gameSceneName);
        }
    }

    void FixedUpdate()
    {
        float x = moveInput.x;
        rb.linearVelocity = new Vector2(x * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            jumpPressed = false;

            if (IsGrounded)
            {
                groundContacts.Clear();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        bool touchingGroundFromAbove = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                touchingGroundFromAbove = true;
                break;
            }
        }

        if (touchingGroundFromAbove && rb.linearVelocity.y <= 0.01f)
            groundContacts.Add(collision.collider);
        else
            groundContacts.Remove(collision.collider);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        groundContacts.Remove(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSceneLoaded) return;

        if (other.CompareTag(finishTag))
        {
            isSceneLoaded = true;
            SceneManager.LoadScene(clearSceneName);
        }
    }
}