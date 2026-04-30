using DTO;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace TripBnotMoshe
{
    public partial class UsersListWindow : Window
    {
        private readonly HttpClient client = new HttpClient();

        public string TeacherId { get; set; }
        public bool ShowOnlyStudents { get; set; }

        public UsersListWindow()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("https://localhost:7094/api/");
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ShowOnlyStudents)
                {
                    var students = await client.GetFromJsonAsync<List<UserDTO>>
                        ($"Users/students/{TeacherId}");

                    dgListOfUsers.ItemsSource = students;
                }
                else
                {
                    var users = await client.GetFromJsonAsync<List<UserDTO>>
                        ($"Users/{TeacherId}");

                    dgListOfUsers.ItemsSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה: " + ex.Message);
            }
        }
    }
}