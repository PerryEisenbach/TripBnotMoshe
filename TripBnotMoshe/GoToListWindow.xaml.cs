using System.Windows;

namespace TripBnotMoshe
{
    public partial class GoToListWindow : Window
    {
        public GoToListWindow()
        {
            InitializeComponent();
        }

        private void OpenUsers(object sender, RoutedEventArgs e)
        {
            new UsersListWindow
            {
                TeacherId = tbTeacherId.Text,
                ShowOnlyStudents = false
            }.Show();
        }

        private void OpenStudents(object sender, RoutedEventArgs e)
        {
            new UsersListWindow
            {
                TeacherId = tbTeacherId.Text,
                ShowOnlyStudents = true
            }.Show();
        }
    }
}