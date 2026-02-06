using UnityEngine;

public class BallController : MonoBehaviour
{
    public float moveSpeed = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate() // Xử lý vật lý nên dùng FixedUpdate cho mượt
    {
        float moveHorizontal = Input.GetAxis("Horizontal"); // A/D hoặc Mũi tên Trái/Phải
        float moveVertical = Input.GetAxis("Vertical");     // W/S hoặc Mũi tên Lên/Xuống

        // Tạo vector lực hướng theo mặt phẳng ngang (X và Z)
        // Lưu ý: Trục Y để bằng 0 vì ta không muốn nó bay lên trời
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Thêm lực vào vật thể
        rb.AddForce(movement * moveSpeed, ForceMode.Force); 
    }
}