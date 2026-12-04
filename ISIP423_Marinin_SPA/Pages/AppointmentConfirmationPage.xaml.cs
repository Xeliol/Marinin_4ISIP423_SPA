using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP423_Marinin_SPA.Pages
{
    public partial class AppointmentConfirmationPage : Page
    {
        private Appointments appointment;

        public AppointmentConfirmationPage(Appointments app)
        {
            appointment = app;
            InitializeComponent();
            DataContext = app;
        }

        private void MasterButton_Click(object sender, RoutedEventArgs e)
        {
            Users master = Core.Context.Users
                .FirstOrDefault(u => u.UserID == appointment.Services.MasterID);
            if (master != null) NavigationService.Navigate(new MasterPage(master));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CurData cur_user = NavigationData.CurrentData as CurData;
            if (cur_user == null)
            {
                MessageBox.Show("Необходимо войти в систему.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Повторная проверка, что слот ещё свободен у этого мастера
            int masterId = Core.Context.Services
                .Where(s => s.ServiceID == appointment.ServiceID)
                .Select(s => s.MasterID)
                .FirstOrDefault();

            var masterServiceIds = Core.Context.Services
                .Where(s => s.MasterID == masterId)
                .Select(s => s.ServiceID)
                .ToList();

            bool slotTaken = Core.Context.Appointments
                .Where(a => masterServiceIds.Contains(a.ServiceID) && a.Reserved)
                .AsEnumerable()
                .Any(a => a.Date == appointment.Date);

            if (slotTaken)
            {
                MessageBox.Show("Этот слот уже занят. Выберите другое время.",
                    "Слот занят", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ConfirmButton.IsEnabled = false;

            Appointments newAppointment = new Appointments
            {
                UserID = cur_user.ID,
                ServiceID = appointment.ServiceID,
                Date = appointment.Date,
                Reserved = true,
                Completed = false
            };

            Core.Context.Appointments.Add(newAppointment);

            try
            {
                Core.Context.SaveChanges();
                MessageBox.Show("Запись прошла успешно!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new AccountPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при записи: {ex.Message}", "Ошибка БД",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ConfirmButton.IsEnabled = true;
            }
        }
    }
}