using System;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Data;

namespace Kiosk_Application
{

    public partial class RankPage : Page
    {
        private ObservableCollection<Ranks> _ranks = new();
        public RankPage()
        {
            InitializeComponent();
            dgRanks.ItemsSource = _ranks;
            LoadRanks();
        }

        private void LoadRanks()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Ranks");
            dgRanks.ItemsSource = dt.DefaultView;
        }


        private void AddRank_Click(object sender, RoutedEventArgs e)
        {
            var inputWindow = new AddRanks(); // custom dialog
            if (inputWindow.ShowDialog() == true)
            {
                string sql = "INSERT INTO Ranks (RankName, Description,CreatedAt, RankType) VALUES (@RankName, @Description, @CreatedAt, @RankType)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RankName", inputWindow.RankName),
                    new SqlParameter("@Description", (object)inputWindow.Description ?? DBNull.Value),
                    new SqlParameter("@CreatedAt", DateTime.Now),
                    new SqlParameter("@RankType", inputWindow.RankType),
                };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);
            }
            LoadRanks();
        }

        private void DeleteRank_Click(object sender, RoutedEventArgs e)
        {
            if (dgRanks.SelectedItem is Ranks selected)
            {
                string sql = "DELETE FROM Ranks WHERE RankId = @Id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", selected.RankId)
                };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);
                _ranks.Remove(selected);
            }
        }

    }

    public class Ranks
    {
        public int RankId { get; set; }
        public string RankName { get; set; } = string.Empty;
        public string Description { get; set; }
        public DateTime CreatedAT { get; set; }
        public bool IsSelected { get; set; }
        public string RankType { get; set; }
    }
}