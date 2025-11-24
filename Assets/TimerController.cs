using UnityEngine;
using UnityEngine.UI; 
using TMPro; 
using System;
using UnityEngine.Serialization;
// ไม่จำเป็นต้องใช้ System.Collections เพราะเราไม่ใช้ Coroutines แล้ว

public class TimerController : MonoBehaviour
{
    // ตัวแปรสำหรับเชื่อมต่อ Animator เพื่อควบคุม Animation ต่างๆ
    public Animator animator;
    public Animator ychAnimator;

    public PatrolMovement patrolMovement;
    
    [Header("Display References")]
    // TextMeshProUGUI สำหรับแสดงผลเวลานับถอยหลังตัวเลขใหญ่
    public TextMeshProUGUI countdownDisplay; 
    
    // TextMeshProUGUI สำหรับแสดงผล H/M/S ในโหมดตั้งค่า
    public TextMeshProUGUI hourText;
    public TextMeshProUGUI minuteText;
    public TextMeshProUGUI secondText;

    [Header("Delimiter References (Optional)")]
    // ตัวคั่นเวลา (เช่น : ) สำหรับโหมดตั้งค่า
    public TextMeshProUGUI hourMinuteDelimiter; 
    public TextMeshProUGUI minuteSecondDelimiter;
    
    [Header("Button References")]
    // อ้างอิงปุ่ม Start และ Pause แยกกัน
    public Button startButton;
    public Button pauseButton; 
    // Container สำหรับปุ่มเพิ่ม/ลดเวลาในโหมดตั้งค่า
    public GameObject settingButtonsContainer;

    [Header("Button Sprites")]
    // Sprite สำหรับปุ่ม Play/Start (ปุ่ม Pause จะใช้ Sprite เดิม)
    public Sprite playSprite; 

    // ตัวแปรสำหรับควบคุม Logic
    private float timeRemaining = 0f;
    private bool isRunning = false;
    private bool isSettingMode = true;

    // ตัวแปรสำหรับเก็บค่าเวลาที่ตั้งไว้
    private int hoursSet = 0;
    private int minutesSet = 0;
    private int secondsSet = 0;
    // ค่าคงที่สำหรับจำกัดค่าเวลา
    private const int MAX_VALUE = 59;
    private const int MAX_HOUR = 99;

    void Start()
    {
        // ตั้งค่าเริ่มต้น: ให้ปุ่ม Start และ Pause แสดงอยู่ตลอด
        UpdateButtonVisibility(true, false); // Start กดได้, Pause กดไม่ได้
        
        UpdateSettingDisplay(); 
        SetMode(true); // เริ่มในโหมดตั้งค่า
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
                
                Debug.Log("Countdown Finished! Holding End Animation.");
                
                // 1. Animation: สั่งไปที่ End และค้างไว้
                if (animator != null)
                {
                    animator.SetBool("Idle", false);
                    animator.SetBool("Loop", false);
                    animator.SetBool("End", true); // **ตั้งเป็น TRUE และค้างไว้**
                    
                    ychAnimator.SetBool("Idle", false);
                    ychAnimator.SetBool("Loop", false);
                    ychAnimator.SetBool("End", true); // **ตั้งเป็น TRUE และค้างไว้**
                    
                    patrolMovement.StopPatrol();
                }

                // 2. UI Logic: **ไม่เรียก SetMode(true)** เพื่อให้ CountdownDisplay ค้างอยู่ที่ 00:00:00 และซ่อน UI ตั้งค่า
                // 3. ปุ่ม: เปิดใช้งาน Start (เพื่อเริ่มใหม่), ปิดใช้งาน Pause
                UpdateButtonVisibility(true, false); 
                
                // 4. แสดง 00:00:00 เป็นค่าสุดท้าย
                UpdateCountdownDisplay(); 
            }
        }
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันควบคุมโหมด (Setting vs. Countdown)
    // ----------------------------------------------------------------------
    private void SetMode(bool settingMode)
    {
        isSettingMode = settingMode;
        
        bool showSettings = isSettingMode;
        
        // ควบคุม Animation (เฉพาะเมื่อเข้าสู่โหมดตั้งค่า หรือ Pause)
        if(animator != null && isSettingMode)
        {
            animator.SetBool("Idle", true);
            animator.SetBool("End", false);
            animator.SetBool("Loop", false);
            
            ychAnimator.SetBool("Idle", true);
            ychAnimator.SetBool("End", false);
            ychAnimator.SetBool("Loop", false);
            
            patrolMovement.StopPatrol();
        }
        
        // ควบคุม UI ที่เกี่ยวข้องกับโหมดตั้งค่า (H/M/S และปุ่มเพิ่มลด)
        if (settingButtonsContainer != null) settingButtonsContainer.SetActive(showSettings);
        if (hourText != null) hourText.gameObject.SetActive(showSettings);
        if (minuteText != null) minuteText.gameObject.SetActive(showSettings);
        if (secondText != null) secondText.gameObject.SetActive(showSettings);
        if (hourMinuteDelimiter != null) hourMinuteDelimiter.gameObject.SetActive(showSettings);
        if (minuteSecondDelimiter != null) minuteSecondDelimiter.gameObject.SetActive(showSettings);
        
        // ควบคุม UI ของเวลานับถอยหลังตัวเลขใหญ่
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
    // ฟังก์ชันจัดการการเปิด/ปิดการใช้งาน (Interactable) ของปุ่ม Start/Pause
    // ----------------------------------------------------------------------
    private void UpdateButtonVisibility(bool canStart, bool canPause)
    {
        // ทำให้ปุ่มแสดงอยู่เสมอ (Active)
        if (startButton != null) 
        {
            startButton.gameObject.SetActive(true); 
            startButton.interactable = canStart; // เปิด/ปิดการใช้งาน Start/Resume
            
            // กำหนด Sprite ให้ปุ่ม Start เสมอ
            Image startImage = startButton.GetComponent<Image>();
            if (startImage != null && playSprite != null)
            {
                startImage.sprite = playSprite;
            }
        }
        if (pauseButton != null) 
        {
            pauseButton.gameObject.SetActive(true); // แสดงเสมอ
            pauseButton.interactable = canPause; // เปิด/ปิดการใช้งาน Pause
        }
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันควบคุมปุ่ม START/RESUME
    // ----------------------------------------------------------------------
   public void StartTimer()
{
    // 1. ตรวจสอบว่ามีการตั้งเวลาหรือไม่
    // (ใช้ timeRemaining <= 0 เพื่อเช็คว่าถึงเวลาจบแล้ว)
    if (hoursSet == 0 && minutesSet == 0 && secondsSet == 0 && timeRemaining <= 0)
    {
        Debug.Log("Please set a time before starting.");
        return; 
    }
    
    // 2. หากเป็นโหมดตั้งค่า ให้ตั้งเวลาเริ่มต้น
    if (isSettingMode)
    {
        SetInitialTime(); 
    }
    // **NEW:** หากเวลาหมดแล้ว (timeRemaining <= 0) แต่ยังไม่ได้กด Reset 
    // ให้ตั้งเวลาเริ่มต้นใหม่ เพื่อให้สามารถกด Start เพื่อเริ่มนับใหม่ได้ทันที
    else if (timeRemaining <= 0 && (hoursSet > 0 || minutesSet > 0 || secondsSet > 0))
    {
        SetInitialTime();
    }
    
    // 3. เริ่มจับเวลาและเปลี่ยนสถานะ UI
    SetMode(false); // ออกจากโหมดตั้งค่า (เปลี่ยน Animation จาก End/Idle เป็น Loop)
    isRunning = true;
    // ปิด Start, เปิด Pause
    UpdateButtonVisibility(false, true); 

    // 4. ควบคุม Animator ให้เป็น Loop
    if(animator != null)
    {
        animator.SetBool("Idle", false);
        animator.SetBool("Loop", true);
        animator.SetBool("End", false); // **ปิด End**
        
        ychAnimator.SetBool("Idle", false);
        ychAnimator.SetBool("Loop", true);
        ychAnimator.SetBool("End", false); // **ปิด End**
        
        patrolMovement.StartPatrol();
    }
}

    // ----------------------------------------------------------------------
    // ฟังก์ชันควบคุมปุ่ม PAUSE
    // ----------------------------------------------------------------------
    public void PauseTimer()
    {
        if (isRunning)
        {
            isRunning = false; // หยุดนับ
            
            // เปิด Start (เพื่อ Resume), ปิด Pause
            UpdateButtonVisibility(true, false); 

            // ควบคุม Animator ให้เป็น Idle (Pause)
            if(animator != null)
            {
                animator.SetBool("Idle", true);
                animator.SetBool("Loop", false);
                animator.SetBool("End", false);
                
                ychAnimator.SetBool("Idle", true);
                ychAnimator.SetBool("Loop", false);
                ychAnimator.SetBool("End", false);
                
                patrolMovement.StopPatrol();
            }
        }
    }

    // ----------------------------------------------------------------------
    // ฟังก์ชันสำหรับรีเซ็ต (เชื่อมต่อกับปุ่ม Reset)
    // ----------------------------------------------------------------------
    public void ResetTimer()
    {
        // รีเซ็ตค่าเวลา
        timeRemaining = 0f; 
        isRunning = false; 
        hoursSet = 0;
        minutesSet = 0;
        secondsSet = 0;
        
        UpdateSettingDisplay(); 
        SetMode(true); // กลับไปสู่โหมดตั้งค่า (และเปลี่ยน Animation เป็น Idle)
        
        // เปิด Start, ปิด Pause
        UpdateButtonVisibility(true, false); 
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันควบคุมค่าเวลา H/M/S
    // ----------------------------------------------------------------------
    private void ClampValue(ref int value, int change, int max)
    {
        value += change;
        if (value < 0) value = 0;
        if (value > max) value = max;
        UpdateSettingDisplay();
        
        // ถ้ามีการเปลี่ยนแปลงค่าในโหมดตั้งค่า ให้มั่นใจว่า isSettingMode เป็น true
        if (!isRunning)
        {
            isSettingMode = true; 
        }
    }
    
    public void IncrementHour() { ClampValue(ref hoursSet, 1, MAX_HOUR); }
    public void DecrementHour() { ClampValue(ref hoursSet, -1, MAX_HOUR); }
    public void IncrementMinute() { ClampValue(ref minutesSet, 1, MAX_VALUE); }
    public void DecrementMinute() { ClampValue(ref minutesSet, -1, MAX_VALUE); }
    public void IncrementSecond() { ClampValue(ref secondsSet, 1, MAX_VALUE); }
    public void DecrementSecond() { ClampValue(ref secondsSet, -1, MAX_VALUE); }
    
    private void SetInitialTime()
    {
        // แปลง H/M/S เป็นวินาทีรวม
        timeRemaining = (hoursSet * 3600f) + (minutesSet * 60f) + secondsSet;
        if (timeRemaining <= 0) timeRemaining = 1f;
    }
    
    private void UpdateSettingDisplay()
    {
        // แสดงผล H/M/S ในโหมดตั้งค่า
        if (hourText != null) hourText.text = hoursSet.ToString("00");
        if (minuteText != null) minuteText.text = minutesSet.ToString("00");
        if (secondText != null) secondText.text = secondsSet.ToString("00");
    }
    
    // ----------------------------------------------------------------------
    // ฟังก์ชันแสดงผลเวลานับถอยหลัง
    // ----------------------------------------------------------------------
    private void UpdateCountdownDisplay()
    {
        TimeSpan time = TimeSpan.FromSeconds(timeRemaining);
        
        if (timeRemaining > 0)
        {
            // แสดงผลในรูปแบบ HH:MM:SS
            countdownDisplay.text = time.ToString(@"hh\:mm\:ss");
        }
        else
        {
            countdownDisplay.text = "00:00:00"; 
        }
    }
}