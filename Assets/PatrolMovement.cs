using UnityEngine;

public class PatrolMovement : MonoBehaviour
{
    // กำหนดความเร็วในการเคลื่อนที่ของตัวละคร
    public float moveSpeed = 3f;

    // เลเยอร์ของวัตถุที่เป็น "กำแพง" หรือจุดสิ้นสุดที่ทำให้ตัวละครต้องกลับทิศทาง
    // (ตอนนี้ใช้ LayerMask เพื่อกรองวัตถุที่ชนเท่านั้น)
    public LayerMask whatIsWall;

    // ตัวแปรควบคุมทิศทางการเคลื่อนที่: true = ซ้าย, false = ขวา
    private bool movingLeft = true;

    private Rigidbody2D rb;

    void Start()
    {
        // ตรวจสอบและดึง Component Rigidbody2D มาใช้งาน
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("PatrolMovement requires a Rigidbody2D component on the same GameObject.");
            enabled = false;
        }
        
        // ** (สำคัญ) ทำให้ตัวละครไม่หมุนด้วยแรงกระทำภายนอก **
        // rb.freezeRotation = true; 
    }

    // *** เราจะใช้ FixedUpdate เพื่อควบคุมการเคลื่อนที่เท่านั้น ***
    void FixedUpdate()
    {
        // 1. การเคลื่อนที่จริง (ใช้ FixedUpdate เพื่อจัดการ Rigidbody)
        float direction = movingLeft ? -1f : 1f; // -1 คือซ้าย, 1 คือขวา

        // กำหนดความเร็วในการเคลื่อนที่ (ตัดการตรวจสอบชนใน Update ออกไป)
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
    }

    // *** ฟังก์ชันสำหรับตรวจสอบการชนแบบ Trigger ***
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 2. ตรวจสอบว่าวัตถุที่ชนอยู่ใน Layer "whatIsWall" หรือไม่
        // ใช้ Bitwise AND (&) เพื่อตรวจสอบว่า Layer ที่ชนอยู่ใน LayerMask ที่กำหนดหรือไม่
        if (((1 << other.gameObject.layer) & whatIsWall) != 0)
        {
            // ถ้าชนกับวัตถุที่เป็นกำแพงที่ต้องการ -> ให้กลับทิศทางทันที
            Flip();
        }
    }

    // ฟังก์ชันสำหรับพลิกทิศทางการเดินและทิศทางของตัวละคร
    void Flip()
    {
        // เปลี่ยนสถานะทิศทางการเดิน
        movingLeft = !movingLeft;

        // พลิกด้านกราฟิกของตัวละคร
        Vector3 newScale = transform.localScale;
        newScale.x *= -1; // คูณด้วย -1 เพื่อสลับเครื่องหมาย (พลิกด้าน)
        transform.localScale = newScale;
    }
}