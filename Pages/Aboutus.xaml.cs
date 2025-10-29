using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kiosk_Application.Pages
{
    /// <summary>
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class Aboutus : Page
    {
        public Aboutus()
        {
            InitializeComponent();
            myScroll.IsManipulationEnabled = true;

            myScroll.TouchDown += (s, e) =>
            {
                //MessageBox.Show("Touch detected");
            };
        }

      
    }
}
