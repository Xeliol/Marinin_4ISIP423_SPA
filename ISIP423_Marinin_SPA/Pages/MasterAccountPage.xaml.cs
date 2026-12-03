using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace ISIP423_Marinin_SPA.Pages
{
    public partial class MasterAccountPage : Page
    {
        private Users _currentUser;

        public MasterAccountPage()
        {
            InitializeComponent();

            var curdata = NavigationData.CurrentData as CurData;
            _currentUser = Core.Context.Users.FirstOrDefault(u => u.UserID == curdata.ID);
            this.DataContext = _currentUser;

            LoadData();
        }

        private void LoadData()
        {
            // Сервисы именно этого мастера (не полагаемся на lazy-loading)
            var serviceIds = Core.Context.Services
                .Where(s => s.MasterID == _currentUser.UserID)
                .Select(s => s.ServiceID)
                .ToList();

            // Все записи с клиентом по этим услугам
            var allAppointments = Core.Context.Appointments
                .Include(a => a.Users)
                .Include(a => a.Services)
                .Where(a => serviceIds.Contains(a.ServiceID) && a.UserID != null)
                .ToList();

            // Все незавершённые (и прошедшие, и будущие) — чтобы мастер видел «зависшие»
            var pending = allAppointments
                .Where(a => a.Reserved && !a.Completed)
                .OrderBy(a => a.Date < DateTime.Now ? 0 : 1)  // сначала «просроченные»
                .ThenBy(a => a.Date)
                .ToList();

            int completedCount = allAppointments.Count(a => a.Completed);

            SessionListBox.ItemsSource = pending;
            TbCompletedCount.Text = completedCount.ToString();
            TbUpcomingCount.Text = pending.Count.ToString();
            TbServicesCount.Text = serviceIds.Count.ToString();

            ServiceListBox.ItemsSource = Core.Context.Services
                .Where(s => s.MasterID == _currentUser.UserID)
                .ToList();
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