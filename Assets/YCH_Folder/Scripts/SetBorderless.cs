using UnityEngine;
using YCH_Folder.Borderless;

namespace YCH_Folder.Scripts
{
    public class SetBorderless : MonoBehaviour
    {
        private static WindowScript WindowScript => FindAnyObjectByType<WindowScript>();
        
    
        public bool isEnableResetWindowSizeAndNoBorder;
    
        private void Awake()
        {
            if (isEnableResetWindowSizeAndNoBorder)
            {
                WindowScript.OnNoBorderBtnClick();
                WindowScript.ResetWindowSize();
            }
        
        }
    
    }
}
