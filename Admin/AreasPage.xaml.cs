using Kiosk_Application.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Kiosk_Application.Admin
{
    /// <summary>
    /// Interaction logic for Areas.xaml
    /// </summary>
    public partial class Areas : Page
    {
        private ObservableCollection<Area> _areas = new();
        public Areas()
        {
            InitializeComponent();
            dgAreas.ItemsSource = _areas;
            LoadAreas();
        }

        private void LoadAreas()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Areas");
            dgAreas.ItemsSource = dt.DefaultView;
        }

        private void AddArea_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteAreas_Click(Object sender, RoutedEventArgs e) 
        {
            
        }

    }

    public class Area
    {
        public int AreaId { get; set; }
        public string AreaName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsSelected { get; set; }
    }
}
