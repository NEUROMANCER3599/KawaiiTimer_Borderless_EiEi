using UnityEngine;

public class PatrolMovement : MonoBehaviour
{
    // กำหนดความเร็วในการเคลื่อนที่ของตัวละคร
    public float moveSpeed = 3f;

    // เลเยอร์ของวัตถุที่เป็น "กำแพง" หรือจุดสิ้นสุดที่ทำให้ตัวละครต้องกลับทิศทาง
    public LayerMask whatIsWall;

    // ตัวแปรควบคุมทิศทางการเคลื่อนที่: true = ซ้าย, false = ขวา
    private bool movingLeft = true;
    
    // ** NEW: ตัวแปรเพื่อควบคุมสถานะการเดิน **
    private bool isPatrolling = true; 

    private Rigidbody2D rb;

    void Start()
    {
     
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("PatrolMovement requires a Rigidbody2D component on the same GameObject.");
            enabled = false;
        }
        StopPatrol();
    }

    void FixedUpdate()
    {
        // 1. ตรวจสอบสถานะการลาดตระเวนก่อนเคลื่อนที่
        if (!isPatrolling)
        {
            // ถ้าไม่ได้ลาดตระเวน ให้หยุดการเคลื่อนที่ทันที
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return; // ออกจาก FixedUpdate
        }
        
        // ถ้า isPatrolling เป็น true ให้ดำเนินการเคลื่อนที่ตามปกติ
        float direction = movingLeft ? -1f : 1f; 
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ตรวจสอบว่าวัตถุที่ชนอยู่ใน Layer "whatIsWall" หรือไม่
        if (((1 << other.gameObject.layer) & whatIsWall) != 0 && isPatrolling)
        {
            // ถ้าชนกับกำแพงและกำลังลาดตระเวนอยู่ -> Flip
            Flip();
        }
    }
    
    // ** NEW: Method สำหรับสั่งให้หยุดเดิน **
    /// <summary>
    /// สั่งให้ตัวละครหยุดการลาดตระเวนทันที
    /// </summary>
    public void StopPatrol()
    {
        isPatrolling = false;
        // รับรองว่า Rigidbody ถูกตั้งค่าเป็นศูนย์ทันที (แม้ FixedUpdate จะยังไม่ทำงาน)
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        Debug.Log(gameObject.name + " has stopped patrolling.");
    }
    
    // ** NEW: Method สำหรับสั่งให้กลับมาเดิน (ทางเลือก) **
    /// <summary>
    /// สั่งให้ตัวละครกลับมาทำการลาดตระเวนต่อ
    /// </summary>
    public void StartPatrol()
    {
        isPatrolling = true;
        Debug.Log(gameObject.name + " has resumed patrolling.");
    }

    // ฟังก์ชันสำหรับพลิกทิศทางการเดินและทิศทางของตัวละคร
    void Flip()
    {
        movingLeft = !movingLeft;
        Vector3 newScale = transform.localScale;
        newScale.x *= -1;
        transform.localScale = newScale;
    }
}