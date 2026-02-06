using UnityEngine;

public class CollisionTest3D : MonoBehaviour
{
    // 1. Xử lý va chạm CỨNG (Đập đầu vào tường)
    // Tham số là "Collision" (chứa thông tin về điểm va chạm, lực va chạm...)
    private void OnCollisionEnter(Collision collision)
    {
        // Chỉ log khi đập vào vật cản (trừ mặt đất ra cho đỡ spam log)
        if (collision.gameObject.name != "Plane") 
        {
            Debug.Log("<color=red>Bốp! Đụng trúng vật cứng: " + collision.gameObject.name + "</color>");
            
            // Đổi màu bóng sang Đỏ cảnh báo
            GetComponent<Renderer>().material.color = Color.red;
        }
    }

    // 2. Xử lý va chạm MỀM (Đi vào vùng Trigger)
    // Tham số là "Collider" (chỉ biết là thằng nào vừa đi vào thôi)
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("<color=green>Check! Đã vào vùng Trigger: " + other.gameObject.name + "</color>");
        
        // Đổi màu bóng sang Xanh lá ăn mừng
        GetComponent<Renderer>().material.color = Color.green;
    }
    
    // Reset màu khi chạy ra khỏi trigger (Optional)
    private void OnTriggerExit(Collider other)
    {
        GetComponent<Renderer>().material.color = Color.white;
    }
}