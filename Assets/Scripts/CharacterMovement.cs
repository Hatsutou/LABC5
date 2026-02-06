using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public CharacterController controller;

    [Header("Settings")]
    public float speed = 12f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Interaction")]
    public float pushPower = 2.0f;

    // --- FIX 1: Đã thêm biến beltVelocity vào đây ---
    private Vector3 beltVelocity; 
    
    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        // 1. Check đất
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        // Reset beltVelocity nếu nhảy lên trời
        if (!isGrounded)
        {
            beltVelocity = Vector3.zero;
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // 2. Di chuyển
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // Cộng thêm vận tốc băng chuyền vào đây
        controller.Move((move * speed + beltVelocity) * Time.deltaTime);

        // 3. Nhảy
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 4. Trọng lực
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // --- FIX 2: GỘP 2 HÀM OnControllerColliderHit THÀNH 1 ---
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // --- PHẦN A: XỬ LÝ BĂNG CHUYỀN (Check trước) ---
        // Kiểm tra xem có đang đứng trên bề mặt nào không (check hướng xuống)
        if (hit.moveDirection.y < -0.3f) 
        {
            ConveyorBelt3D belt = hit.collider.GetComponent<ConveyorBelt3D>();
            if (belt != null)
            {
                beltVelocity = belt.pushVelocity;
            }
            else
            {
                // Nếu đứng trên sàn thường thì tắt lực đẩy băng chuyền
                beltVelocity = Vector3.zero;
            }
        }

        // --- PHẦN B: XỬ LÝ ĐẨY VẬT THỂ (Push Rigidbody) ---
        Rigidbody body = hit.collider.attachedRigidbody;

        // Nếu vật ko có Rigidbody hoặc là vật tĩnh -> Thoát hàm luôn
        if (body == null || body.isKinematic) return;

        // Nếu đang đứng trên đầu vật thể -> Không đẩy (tránh bị trượt chân)
        if (hit.moveDirection.y < -0.3f) return;

        // Tính hướng đẩy
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Tác dụng lực (Unity 6 dùng linearVelocity thay vì velocity)
        // Nếu ông dùng Unity bản cũ hơn 6 thì đổi thành body.velocity
        body.linearVelocity = pushDir * pushPower;
    }
}