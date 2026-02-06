using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Kéo PlayerBall vào đây
    public float smoothSpeed = 0.125f; // Độ mượt khi di chuyển (0 -> 1)
    public Vector3 offset; // Khoảng cách giữa cam và bóng

    void Start()
    {
        // Tự động tính khoảng cách hiện tại giữa Cam và Bóng lúc bắt đầu game
        // Giúp ông đỡ phải ngồi chỉnh số bằng tay
        if (target != null)
        {
            offset = transform.position - target.position;
        }
    }

    // Dùng LateUpdate để xử lý Camera
    // Tại sao? Vì Physics tính toán ở FixedUpdate, Logic ở Update
    // Camera đi sau cùng (Late) để đảm bảo nhân vật đã di chuyển xong rồi mới bám theo -> Chống giật hình
    void LateUpdate()
    {
        if (target == null) return;

        // Vị trí mong muốn = Vị trí nhân vật + Khoảng cách bù (offset)
        Vector3 desiredPosition = target.position + offset;
        
        // Dùng Lerp để làm mượt chuyển động (camera sẽ lướt theo bóng chứ không dính cứng đơ)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        
        transform.position = smoothedPosition;
    }
}
