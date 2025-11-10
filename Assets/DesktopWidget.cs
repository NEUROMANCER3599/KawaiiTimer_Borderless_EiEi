using UnityEngine;
using System.Runtime.InteropServices;
using System;

public class WindowsWidget : MonoBehaviour
{
    // *** 1. WINDOWS API CONSTANTS ***
    
    // ค่าคงที่สำหรับ GetWindowLong และ SetWindowLong (กำหนดสไตล์ของหน้าต่าง)
    private const int GWL_EXSTYLE = -20;
    
    // สไตล์เสริม (Extended Styles) ที่เราต้องการ
    private const uint WS_EX_LAYERED = 0x00080000;      // สำหรับความโปร่งใส (Transparency)
    private const uint WS_EX_TRANSPARENT = 0x00000020;    // สำหรับการคลิกทะลุ (Click-Through)
    private const uint WS_EX_TOPMOST = 0x00000008;      // สำหรับอยู่ด้านบนสุดเสมอ (Always On Top)
    
    // ค่าคงที่สำหรับ SetLayeredWindowAttributes
    private const int LWA_COLORKEY = 0x00000001;        // กำหนดให้ใช้สีพื้นหลังเป็นกุญแจความโปร่งใส
    
    // สีที่เราต้องการให้โปร่งใส (ต้องตรงกับสีพื้นหลังของกล้องหลัก!)
    // ตัวอย่างนี้คือ สี Magenta (R=255, G=0, B=255)
    // การแปลงเป็น Hex (BBGGRR) สำหรับ Windows API: FF00FF -> 0x00FF00FF
    private const uint COLOR_KEY = 0x00FF00FF; 

    // *** 2. WINDOWS API FUNCTIONS (P/Invoke) ***

    // สำหรับหา Handle ของหน้าต่างปัจจุบัน
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    // สำหรับตั้งค่าสไตล์ของหน้าต่าง
    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    // สำหรับตั้งค่าคุณสมบัติความโปร่งใส
    [DllImport("user32.dll")]
    private static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

    // สำหรับจัดการหน้าต่าง (เช่น ตั้งค่าให้อยู่บนสุด)
    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    // ค่าคงที่สำหรับ SetWindowPos (ใช้ในการตั้งค่า Always On Top)
    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOSIZE = 0x0001;

    // ----------------------------------------------------------------------
    // *** 3. UNITY LIFECYCLE ***
    // ----------------------------------------------------------------------

    void Start()
    {
        // โค้ดนี้จะทำงานเมื่อแอปพลิเคชันถูกรันเป็นไฟล์ .exe บน Windows เท่านั้น
        // และจะไม่ทำงานเมื่อทดสอบใน Editor
        if (Application.platform != RuntimePlatform.WindowsPlayer)
        {
            Debug.LogWarning("Windows API Widget only works on Windows build.");
            return;
        }

        SetupWidgetWindow();
    }

    private void SetupWidgetWindow()
    {
        // A. หา Handle ของหน้าต่าง Unity
        IntPtr hWnd = GetActiveWindow();
        if (hWnd == IntPtr.Zero) return;

        // B. ตั้งค่าสไตล์เสริม (WS_EX_LAYERED, WS_EX_TRANSPARENT, WS_EX_TOPMOST)
        // เพื่อให้หน้าต่างโปร่งใส, คลิกทะลุได้ และอยู่ด้านบนสุดเสมอ
        uint extendedStyle = WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOPMOST;
        SetWindowLong(hWnd, GWL_EXSTYLE, extendedStyle);

        // C. ตั้งค่าความโปร่งใส (Color Key)
        // ทุกพิกเซลที่เป็นสี Magenta (COLOR_KEY) จะถูกทำให้โปร่งใส
        SetLayeredWindowAttributes(hWnd, COLOR_KEY, 0, LWA_COLORKEY);

        // D. ยืนยันตำแหน่ง (Always On Top)
        // ตั้งค่าหน้าต่างให้อยู่ด้านบนสุดเสมอ
        SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);

        Debug.Log("Window has been set up as a desktop widget.");

        // *เพิ่มเติม: ลบขอบหน้าต่าง (Border)
        // คุณควรลบขอบหน้าต่างในการตั้งค่า Build Settings -> Player Settings
        // โดยตั้งค่า 'Fullscreen Mode' เป็น Windowed และตั้งค่าความละเอียดตามที่ต้องการ
    }
}