using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace ISIP423_Marinin_SPA.Pages
{
    public partial class MasterAccountPage : Page
    {
        private Users _currentUser;
        private List<int> services = new List<int>();

        public MasterAccountPage()
        {
            InitializeComponent();

            var curdata = NavigationData.CurrentData as CurData;
            _currentUser = Core.Context.Users.FirstOrDefault(u => u.UserID == curdata.ID);
            this.DataContext = _currentUser;

            services = _currentUser.Services.Select(s => s.ServiceID).ToList();
            LoadData();
        }

        private void LoadData()
        {
            var allAppointments = Core.Context.Appointments
                .Where(a => services.Contains(a.Services.ServiceID) && a.UserID != null)
                .ToList();

            var upcoming = allAppointments
                .Where(a => a.Reserved && !a.Completed && a.Date >= DateTime.Now)
                .OrderBy(a => a.Date)
                .ToList();

            int completedCount = allAppointments.Count(a => a.Completed);

            SessionListBox.ItemsSource = upcoming;
            TbCompletedCount.Text = completedCount.ToString();
            TbUpcomingCount.Text = upcoming.Count.ToString();
            TbServicesCount.Text = _currentUser.Services.Count.ToString();

            ServiceListBox.ItemsSource = _currentUser.Services.ToList();
        }

        private void ChangePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.jfif;*.png;*.bmp;*.gif;*.tif;*.tiff",
                Title = "Выберите изображение"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                string newPath = ImageHelper.ProcessAndSaveImage(dialog.FileName, 250);
                _currentUser.ImagePath = newPath;
                Core.Context.SaveChanges();
                UserPhotoImage.Source = ImageHelper.LoadPreviewFromRelative(newPath);
                MessageBox.Show("Фото успешно обновлено!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении фото: {ex.Message}");
            }
        }

        private void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationData.CurrentData = new CurData { ID = -1, Login = "Anon", Type = 0 };
            MessageBox.Show("Выход выполнен.");
            NavigationService.Navigate(new StartPage());
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Appointments app)
            {
                if (MessageBox.Show($"Отметить запись клиента {app.Users?.Name} как выполненную?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                app.Completed = true;
                Core.Context.SaveChanges();
                LoadData();
            }
        }

        private void ManageAppointmentsButton_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new AppointmentsTabPage());

        private void ManageServicesButton_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new ServicesTabPage());
    }
}