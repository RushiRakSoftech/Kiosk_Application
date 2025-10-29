using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Kiosk_Application.Helpers
{
    class KeyBoardHelper
    {

        public void ShowTouchKeyboard()
        {
            try
            {
                var tabTip = Process.GetProcessesByName("TabTip").FirstOrDefault();

                if (tabTip == null)
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = "explorer.exe",
                        Arguments = @"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe",
                        UseShellExecute = true
                    });
                }
            }
            catch
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName = "explorer.exe",
                    Arguments = @"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe",
                    UseShellExecute = true
                });
            }
        }

        public void CloseTouchKeyboard()
        {
            try
            {

                var tabTips = Process.GetProcessesByName("TabTip");

                foreach (var tabTip in tabTips)
                {
                    tabTip.Kill();
                }
            }
            catch
            {

            }
        }
    }
}
