using UnityEngine;

// บังคับให้ Unity ใส่ Rigidbody2D ให้เราอัตโนมัติถ้าลืมใส่
[RequireComponent(typeof(Rigidbody2D))] 
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        // ดึงคอมโพเนนต์ฟิสิกส์มาใช้
        rb = GetComponent<Rigidbody2D>(); 
    }

    void Update()
    {
        // รับค่าการกดปุ่ม (WASD หรือ ลูกศร)
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        // สั่งเดินด้วยระบบฟิสิกส์ (รับรองว่าชนกำแพงแล้วติดหนึบ ไม่ทะลุแน่นอน!)
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}