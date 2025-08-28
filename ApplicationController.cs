using Kiosk_Application.Model;
using Kiosk_Application.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace Kiosk_Application
{
    class ApplicationController
    {
        static ApplicationController _instance;

        private ApplicationController() { }

        public static ApplicationController GetInstance()
        {
            if (_instance == null)
                _instance = new ApplicationController();
            return _instance;
        }

        Border _stage;



        public void GoToPage(ApplicationPage page)
        {
            switch (page)
            {
                case ApplicationPage.MainFormControl:
                   // _stage.Child = new MainFormControl();
                    break;
            }
        }

        public void SetStage(Border Stage)
        {
            _stage = Stage;
        }

    }
}
