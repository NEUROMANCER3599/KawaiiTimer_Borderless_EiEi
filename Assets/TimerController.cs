using UnityEngine;
using UnityEngine.UI; // สำคัญ: ต้องใช้เพื่ออ้างอิงถึง Text และ Button
using System;
using TMPro;

public class TimerController : MonoBehaviour
{
    // ตัวแปรที่ใช้สำหรับเชื่อมต่อกับ UI ใน Inspector
    [Header("UI References")]
    public TextMeshProUGUI timerText;
    public Button startStopButton;

    // ตัวแปรสำหรับควบคุม Logic
    private float currentTime = 0f;
    private bool isRunning = false;

    void Update()
    {
        // หาก isRunning เป็นจริง (กำลังจับเวลา) ให้เพิ่มค่าเวลา
        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    // ฟังก์ชัน Public ที่เชื่อมต่อกับปุ่ม On Click()
    public void ToggleTimer()
    {
        // สลับสถานะ isRunning (Start -> Stop หรือ Stop -> Start)
        isRunning = !isRunning;

        // อัปเดตข้อความบนปุ่มตามสถานะใหม่
        if (startStopButton != null)
        {
            TextMeshProUGUI buttonText = startStopButton.GetComponentInChildren<TextMeshProUGUI>();
            if (isRunning)
            {
                buttonText.text = "STOP";
            }
            else
            {
                buttonText.text = "START";
            }
        }
    }

    // ฟังก์ชันสำหรับแปลงค่าเวลา (float) ให้เป็นรูปแบบที่อ่านง่าย
    private void UpdateTimerDisplay()
    {
        // คำนวณเป็นนาทีและวินาที
        TimeSpan time = TimeSpan.FromSeconds(currentTime);
        
        // แสดงผลในรูปแบบ Minutes:Seconds:Milliseconds
        // เช่น 01:23.456
        timerText.text = time.ToString(@"mm\:ss\.fff");
    }
    
    // (Optional) ฟังก์ชันสำหรับรีเซ็ตเวลา
    public void ResetTimer()
    {
        currentTime = 0f;
        isRunning = false; // หยุดเวลาด้วย
        UpdateTimerDisplay(); // แสดง 00:00.000
        
        // หากต้องการรีเซ็ตปุ่ม
        if (startStopButton != null)
        {
            startStopButton.GetComponentInChildren<TextMeshProUGUI>().text = "START";
        }
    }
}