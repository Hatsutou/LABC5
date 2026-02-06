using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    
    [Header("Components")]
    private Rigidbody2D rb;
    private Collider2D playerCollider;

    // Biến lưu trữ cái sàn OneWay mà nhân vật đang đứng lên
    private GameObject currentOneWayPlatform;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        // --- DI CHUYỂN (Sửa lại logic) ---
        float moveInput = Input.GetAxisRaw("Horizontal"); // Dùng GetAxisRaw cho dứt khoát

        if (moveInput != 0)
        {
            // Chỉ set vận tốc khi người chơi THỰC SỰ bấm phím
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }
        // ELSE: Nếu không bấm phím (moveInput == 0), ĐỪNG set velocity về 0.
        // Hãy để Ma sát (Linear Drag) hoặc Băng chuyền tự xử lý vận tốc.

        // --- XỬ LÝ NHẢY (Giữ nguyên) ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
             if ((Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) && currentOneWayPlatform != null)
            {
                StartCoroutine(DisableCollision());
            }
            else
            {
                Jump();
            }
        }
    }

    void Jump()
    {
        // Reset vận tốc Y để nhảy dứt khoát hơn (fix double jump bị yếu nếu đang rơi)
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); 
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    // Coroutine để tắt va chạm trong 0.5 giây rồi bật lại
    private IEnumerator DisableCollision()
    {
        Collider2D platformCollider = currentOneWayPlatform.GetComponent<Collider2D>();
        
        // Tắt va chạm giữa Player và Sàn này
        Physics2D.IgnoreCollision(playerCollider, platformCollider, true);
        
        yield return new WaitForSeconds(0.5f); // Thời gian rơi xuống
        
        // Bật lại va chạm (để lần sau còn đứng lên được)
        Physics2D.IgnoreCollision(playerCollider, platformCollider, false);
    }

    // --- CHECK VA CHẠM VỚI SÀN ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("OneWay"))
        {
            currentOneWayPlatform = collision.gameObject;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("OneWay"))
        {
            currentOneWayPlatform = null;
        }
    }
} 