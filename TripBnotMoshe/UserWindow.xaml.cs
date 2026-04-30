using DTO;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TripBnotMoshe
{
    public partial class UserWindow : Window
    {
        private readonly HttpClient client = new HttpClient();

        public UserWindow()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("https://localhost:7094/api/");
        }
        //פונקציה להוספת משתמש
        private async void SaveUser(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(tbClassNumber.Text, out int classNum))
                {
                    MessageBox.Show("מספר כיתה לא תקין");
                    return;
                }

                var user = new UserDTO
                {
                    UserId = tbUserID.Text,
                    FirstName = tbFirstName.Text,
                    LastName = tbLastName.Text,
                    ClassNumber = classNum,
                    UserType = (cbUserType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString()
                };

                var response = await client.PostAsJsonAsync("Users", user);

                if (response.IsSuccessStatusCode)
                    MessageBox.Show("נשמר בהצלחה");
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("שגיאה: " + error);
                }
            }
            catch
            {
                MessageBox.Show("שגיאה בגישה לשרת");
            }
        }
    }
}