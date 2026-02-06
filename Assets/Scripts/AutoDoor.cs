using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    public GameObject doorObj; // Kéo cái Cửa vào đây
    public Vector3 openPositionOffset = new Vector3(0, 3, 0); // Cửa bay lên 3 mét
    
    private Vector3 closedPos;
    private Vector3 targetPos;

    void Start()
    {
        if(doorObj != null) 
        {
            closedPos = doorObj.transform.position;
            targetPos = closedPos;
        }
    }

    void Update()
    {
        // Làm cửa di chuyển mượt mà
        if (doorObj != null)
        {
            doorObj.transform.position = Vector3.Lerp(doorObj.transform.position, targetPos, Time.deltaTime * 5f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // In ra tên vật thể vừa chạm vào thảm để kiểm tra
        Debug.Log("Có vật chạm vào thảm: " + other.gameObject.name + " - Tag: " + other.tag);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Đúng là Player. Mở cửa");
            targetPos = closedPos + openPositionOffset;
        }
        else 
        {
             Debug.Log("Sai Tag rồi! Tag hiện tại là: " + other.tag);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetPos = closedPos; // Đóng
        }
    }
}