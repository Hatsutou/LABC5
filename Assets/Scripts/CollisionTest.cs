using UnityEngine;

public class CollisionTest : MonoBehaviour
{
    // Xử lý va chạm CỨNG (đập vào tường)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"<color=red>Đã va chạm cứng với: {collision.gameObject.name}</color>");
        
        // Đổi màu nhân vật sang Đỏ để dễ nhận biết
        GetComponent<SpriteRenderer>().color = Color.red;
    }

    // Xử lý va chạm MỀM (đi xuyên qua trigger)
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"<color=green>Đã đi vào vùng Trigger: {other.gameObject.name}</color>");
        
        // Đổi màu nhân vật sang Xanh lá
        GetComponent<SpriteRenderer>().color = Color.green;
    }
    
    // (Optional) Reset màu khi rời khỏi trigger
    private void OnTriggerExit2D(Collider2D other)
    {
        GetComponent<SpriteRenderer>().color = Color.white;
    }
}