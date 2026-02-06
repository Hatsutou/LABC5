using UnityEngine;

public class OneWayPlatform3D : MonoBehaviour
{
    [Header("Setup")]
    // Kéo cái BoxCollider (Sàn cứng) của chính vật thể này vào đây
    public Collider platformCollider; 

    private Transform playerTransform;
    private Collider playerCollider;

    void Start()
    {
        // 1. Tự động tìm Player bằng Tag (Đảm bảo Player có tag "Player")
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerCollider = playerObj.GetComponent<Collider>(); // Lấy CharacterController hoặc CapsuleCollider
        }
        else
        {
            Debug.LogError("LỖI: Không tìm thấy Player! Hãy kiểm tra lại Tag 'Player'.");
        }

        // Nếu quên chưa kéo Collider sàn vào thì tự lấy luôn
        if (platformCollider == null)
        {
            platformCollider = GetComponent<Collider>();
        }
    }

    void Update()
    {
        if (playerTransform == null || platformCollider == null) return;

        // 2. Lấy vị trí chân Player và mặt sàn
        // bounds.min.y là điểm thấp nhất (gót chân)
        float playerFeetY = playerCollider.bounds.min.y;
        float platformTopY = platformCollider.bounds.max.y;

        // 3. Logic "Thần thánh":
        // Nếu chân cao hơn mặt sàn (cho phép lún nhẹ 0.2 đơn vị để mượt) -> BẬT va chạm (Đứng được)
        // Ngược lại -> TẮT va chạm (Xuyên qua)
        
        // Điều kiện để Đứng: Chân phải cao hơn sàn VÀ (Optional) không đang giữ nút S
        bool isAbove = playerFeetY >= (platformTopY - 0.2f);

        // Bổ sung: Nếu muốn bấm S để tụt xuống
        bool isPressingDown = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

        // Quyết định cuối cùng: Có cho va chạm không?
        // Va chạm KHI: Đang ở trên VÀ Không bấm nút xuống
        bool shouldCollide = isAbove && !isPressingDown;

        // Physics.IgnoreCollision(A, B, true) là TẮT va chạm (Xuyên)
        // Physics.IgnoreCollision(A, B, false) là BẬT va chạm (Đứng)
        // Nên tham số thứ 3 sẽ là phủ định của shouldCollide (!shouldCollide)
        Physics.IgnoreCollision(playerCollider, platformCollider, !shouldCollide);
    }
}