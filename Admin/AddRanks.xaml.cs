using System.Windows;
using System.Windows.Controls;

namespace Kiosk_Application
{
    public partial class AddRanks : Window
    {
        public string RankName { get; private set; } = string.Empty;
        public string Description { get; private set; }
        public string RankType { get; private set; }

        public AddRanks()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRankName.Text))
            {
                MessageBox.Show("Rank Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRankType.Text))
            {
                MessageBox.Show("Rank Type is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RankName = txtRankName.Text.Trim();
            Description = txtDescription.Text;
            RankType = txtRankType.Text;
            //string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}