using UnityEngine;
using UnityEngine.UI; 
using TMPro; 
using System;

public class TimerController : MonoBehaviour
{
    // ตัวแปรใหม่สำหรับเชื่อมต่อ Animator
    public Animator animator;
    
    [Header("Display References")]
    public TextMeshProUGUI countdownDisplay; 
    
    // ... (ส่วนอ้างอิง Text และ Delimiter อื่น ๆ ยังคงเดิม)

    public TextMeshProUGUI hourText;
    public TextMeshProUGUI minuteText;
    public TextMeshProUGUI secondText;

    [Header("Delimiter References (Optional)")]
    public TextMeshProUGUI hourMinuteDelimiter; 
    public TextMeshProUGUI minuteSecondDelimiter;
    
    [Header("Button References")]
    public Button startStopButton;
    public GameObject settingButtonsContainer;

    [Header("Button Sprites")]
    public Sprite playSprite;
    public Sprite pauseSprite;

    // ตัวแปรสำหรับควบคุม Logic
    private float timeRemaining = 0f;
    private bool isRunning = false;
    private Image buttonImage;
    private bool isSettingMode = true;

    // ... (ส่วนตัวแปรค่าเวลาและค่าคงที่ยังคงเดิม)
    private int hoursSet = 0;
    private int minutesSet = 0;
    private int secondsSet = 0;
    private const int MAX_VALUE = 59;
    private const int MAX_HOUR = 99;

    void Start()
    {
        if (startStopButton != null)
        {
            buttonImage = startStopButton.GetComponent<Image>();
            if (buttonImage != null && playSprite != null)
            {
                buttonImage.sprite = playSprite;
            }
        }
        
        UpdateSettingDisplay(); 
        SetMode(true); 
    }

   void Update()
    {
        if (isRunning && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateCountdownDisplay();

            // ตรวจสอบเมื่อเวลานับถอยหลังถึงศูนย์
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                isRunning = false;
                
                Debug.Log("Countdown Finished!");
                
                // --- 1. Animation Logic: สั่งไปที่ End และค้างไว้ ---
                if (animator != null)
                {
                    animator.SetBool("Idle", false);
                    animator.SetBool("Loop", false);
                    animator.SetBool("End", true); // **สั่งให้เล่น End และค้างอยู่**
                }

                // --- 2. UI Logic: เปิดโหมดตั้งค่าด้วยการสั่งเปิด UI โดยตรง ---
                
                // a. ตั้งค่าสถานะเป็น Setting Mode
                isSettingMode = true; 
                
                // b. เปลี่ยนปุ่มเป็น Play
                if (buttonImage != null && playSprite != null)
                {
                    buttonImage.sprite = playSprite;
                }
                
                // c. แสดง 00:00:00 เป็นค่าสุดท้าย
                UpdateCountdownDisplay(); 
                
                // d. เปิดส่วนตั้งค่า H/M/S (Manually SetMode(true) UI)
                bool showSettings = true;
                if (settingButtonsContainer != null) settingButtonsContainer.SetActive(showSettings);
                if (hourText != null) hourText.gameObject.SetActive(showSettings);
                if (minuteText != null) minuteText.gameObject.SetActive(showSettings);
                if (secondText != null) secondText.gameObject.SetActive(showSettings);
                if (hourMinuteDelimiter != null) hourMinuteDelimiter.gameObject.SetActive(showSettings);
                if (minuteSecondDelimiter != null) minuteSecondDelimiter.gameObject.SetActive(showSettings);
                
                // e. ซ่อน Countdown Display (ตัวเลขใหญ่)
                if (countdownDisplay != null) 
                {
                    countdownDisplay.gameObject.SetActive(!showSettings);
                    countdownDisplay.text = ""; // Clear the text
                }

                // f. อัปเดตตัวเลขตั้งค่า (H/M/S) ให้แสดง 00:00:00
                UpdateSettingDisplay();
            }
        }
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันควบคุมโหมด (Setting vs. Countdown)
    // ----------------------------------------------------------------------
    private void SetMode(bool settingMode)
    {
        isSettingMode = settingMode;
        
        // **ส่วนนี้จะถูกเรียกเฉพาะตอน Reset/Start เพื่อเซ็ต Animation ไป Idle/Loop**
        bool showSettings = isSettingMode;
        
        // ... (โค้ดควบคุม UI เดิม)
        if(animator != null && isSettingMode)
        {
            animator.SetBool("Idle", true);
            animator.SetBool("End", false);
            animator.SetBool("Loop", false);
        }
        
        if (settingButtonsContainer != null) settingButtonsContainer.SetActive(showSettings);
        if (hourText != null) hourText.gameObject.SetActive(showSettings);
        if (minuteText != null) minuteText.gameObject.SetActive(showSettings);
        if (secondText != null) secondText.gameObject.SetActive(showSettings);
        if (hourMinuteDelimiter != null) hourMinuteDelimiter.gameObject.SetActive(showSettings);
        if (minuteSecondDelimiter != null) minuteSecondDelimiter.gameObject.SetActive(showSettings);
        
        if (countdownDisplay != null)
        {
            countdownDisplay.gameObject.SetActive(!showSettings);
            
            if (showSettings)
            {
                countdownDisplay.text = ""; 
            }
        }
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันควบคุมปุ่ม START/STOP
    // ----------------------------------------------------------------------
   public void ToggleTimer()
{
    // *** เพิ่มการตรวจสอบสถานะ End ก่อน ***
    // หากอยู่ในสถานะ End Animation (เวลาหมดแล้ว) ให้เริ่มจับเวลาใหม่
    if (animator != null && animator.GetBool("End"))
    {
        // 1. ตรวจสอบว่ามีการตั้งเวลาหรือไม่ (ในกรณีที่ผู้ใช้ตั้งเวลาใหม่หลังจาก End)
        if (hoursSet == 0 && minutesSet == 0 && secondsSet == 0)
        {
            Debug.Log("Please set a time before starting.");
            return;
        }

        // 2. ออกจากโหมดตั้งค่า (UI cleanup)
        SetMode(false); 
        
        // 3. ตั้งเวลาเริ่มต้น (ใช้ค่าที่ตั้งไว้)
        SetInitialTime(); 
        
        // 4. Start/Resume Logic:
        isRunning = true;
        buttonImage.sprite = pauseSprite;
        
        // 5. ควบคุม Animator ให้กลับไป Loop
        animator.SetBool("Idle", false);
        animator.SetBool("Loop", true);
        animator.SetBool("End", false); 
        
        return; // สิ้นสุดฟังก์ชัน
    }
    // **********************************

    // Logic เดิมสำหรับการ Start ครั้งแรก หรือ Pause/Resume ปกติ

    if (isSettingMode)
    {
        // START: (จากโหมด Idle/ตั้งค่า)
        
        // 1. ตรวจสอบว่ามีการตั้งเวลาหรือไม่
        if (hoursSet == 0 && minutesSet == 0 && secondsSet == 0)
        {
            Debug.Log("Please set a time before starting.");
            return; 
        }
        
        SetMode(false); 
        SetInitialTime();
        isRunning = true;
        buttonImage.sprite = pauseSprite;
        
        // ควบคุม Animator ให้เป็น Loop
        if(animator != null)
        {
            animator.SetBool("Idle", false);
            animator.SetBool("Loop", true);
            animator.SetBool("End", false);
        }
    }
    else
    {
        // PAUSE/RESUME: (ขณะอยู่ใน Loop)
        isRunning = !isRunning;
        if (isRunning)
        {
            // RESUME:
            if(animator != null)
            {
                animator.SetBool("Loop", true);
                animator.SetBool("Idle", false);
            }
            buttonImage.sprite = pauseSprite;
        }
        else
        {
            // PAUSE:
            if(animator != null)
            {
                animator.SetBool("Idle", true);
                animator.SetBool("Loop", false);
            }
            buttonImage.sprite = playSprite;
        }
    }
}

    // ฟังก์ชันสำหรับรีเซ็ต (เชื่อมต่อกับปุ่ม Reset)
    public void ResetTimer()
    {
        // รีเซ็ตค่าเวลาที่นับและค่าตั้งไว้
        timeRemaining = 0f; 
        isRunning = false; 
        hoursSet = 0;
        minutesSet = 0;
        secondsSet = 0;
        
        UpdateSettingDisplay(); 
        SetMode(true); // กลับไปสู่โหมดตั้งค่า (SetMode จะจัดการให้เป็น Idle)
        
        // อัปเดตรูปภาพบนปุ่ม Start/Stop ให้กลับไปเป็น Play
        if (buttonImage != null && playSprite != null)
        {
            buttonImage.sprite = playSprite;
        }
        
        // *** ไม่ต้องเรียก Animator ตรงนี้เพราะ SetMode(true) จะจัดการให้แล้ว ***
    }
    
    // ... (ฟังก์ชัน Increment/Decrement ยังคงเดิม)
    
    private void ClampValue(ref int value, int change, int max)
    {
        value += change;
        if (value < 0) value = 0;
        if (value > max) value = max;
        UpdateSettingDisplay();
    }
    
    public void IncrementHour() { ClampValue(ref hoursSet, 1, MAX_HOUR); }
    public void DecrementHour() { ClampValue(ref hoursSet, -1, MAX_HOUR); }
    public void IncrementMinute() { ClampValue(ref minutesSet, 1, MAX_VALUE); }
    public void DecrementMinute() { ClampValue(ref minutesSet, -1, MAX_VALUE); }
    public void IncrementSecond() { ClampValue(ref secondsSet, 1, MAX_VALUE); }
    public void DecrementSecond() { ClampValue(ref secondsSet, -1, MAX_VALUE); }
    
    // ... (ฟังก์ชัน SetInitialTime และ UpdateSettingDisplay ยังคงเดิม)
    
    private void SetInitialTime()
    {
        timeRemaining = (hoursSet * 3600f) + (minutesSet * 60f) + secondsSet;
        if (timeRemaining <= 0) timeRemaining = 1f;
    }
    
    private void UpdateSettingDisplay()
    {
        if (hourText != null) hourText.text = hoursSet.ToString("00");
        if (minuteText != null) minuteText.text = minutesSet.ToString("00");
        if (secondText != null) secondText.text = secondsSet.ToString("00");
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันแสดงผล
    // ----------------------------------------------------------------------
    private void UpdateCountdownDisplay()
    {
        TimeSpan time = TimeSpan.FromSeconds(timeRemaining);
        
        if (timeRemaining > 0)
        {
            countdownDisplay.text = time.ToString(@"hh\:mm\:ss");
        }
        else
        {
            countdownDisplay.text = "00:00:00"; 
            // *** สำคัญ: ไม่ต้องเรียก Animator.SetBool ตรงนี้ เพราะถูกเรียกใน Update() แล้ว ***
        }
    }
}