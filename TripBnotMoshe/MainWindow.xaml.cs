using System.Windows;

namespace TripBnotMoshe
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenUserWindow(object sender, RoutedEventArgs e)
        {
            new UserWindow().Show();
        }

        private void OpenListWindow(object sender, RoutedEventArgs e)
        {
            new GoToListWindow().Show();
        }
        private void OpenMapWindow(object sender, RoutedEventArgs e)
        {
            new MapWindow().Show();
        }
        private void OpenDistanceWindow(object sender, RoutedEventArgs e)
        {
            new DistanceWindow().Show();
        }
    }
}