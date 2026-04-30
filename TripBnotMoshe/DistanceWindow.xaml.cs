using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace TripBnotMoshe
{
    public partial class DistanceWindow : Window
    {
        private readonly HttpClient client = new HttpClient();

        public DistanceWindow()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("https://localhost:7094/api/");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           
        }

        private async void CheckDistance(object sender, RoutedEventArgs e)
        {
            try
            {
                var teacherId = tbTeacherId.Text;

                var response = await client.PostAsJsonAsync(
                    "Locations/check-distance",
                    teacherId
                );

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("שגיאה מהשרת");
                    return;
                }

                var data = await response.Content.ReadFromJsonAsync<List<DistanceResult>>();

                lbResults.Items.Clear();

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        lbResults.Items.Add($"{item.UserId} - {item.DistanceKm:F2} ק״מ");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

    public class DistanceResult
    {
        public string UserId { get; set; } = string.Empty;
        public double DistanceKm { get; set; }
    }
}