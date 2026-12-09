using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ISIP423_Marinin_SPA.Pages
{
    public partial class StartPage : Page
    {
        // Вспомогательный класс для отображения карточки мастера с отфильтрованными услугами
        public class MasterCardItem
        {
            public Users Master { get; set; }
            public string Name => Master.Name;
            public string ImagePath => Master.ImagePath;
            public List<Services> FilteredServices { get; set; }
        }

        public StartPage()
        {
            InitializeComponent();

            List<string> sortItems = Core.Context.ServiceTypes.Select(t => t.Name).ToList();
            sortItems.Add("Пусто");
            SortBox.ItemsSource = sortItems;
            SortBox.SelectedItem = "Пусто";

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string selectedType = SortBox.SelectedItem as string;
            string searchText = SearchBox.Text?.ToLower().Trim() ?? "";

            bool hasTypeFilter = !string.IsNullOrEmpty(selectedType) && selectedType != "Пусто";
            bool hasSearchFilter = !string.IsNullOrWhiteSpace(searchText);

            var masters = Core.Context.Users.Where(u => u.TypeID == 2).ToList();

            var result = masters
                .Select(m => new MasterCardItem
                {
                    Master = m,
                    FilteredServices = m.Services
                        .Where(s => (!hasTypeFilter || (s.ServiceTypes != null && s.ServiceTypes.Name == selectedType)) &&
                                    (!hasSearchFilter || s.Name.ToLower().Contains(searchText)))
                        .ToList()
                })
                .Where(item => item.FilteredServices.Any())
                .ToList();

            MasterListBox.ItemsSource = result;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button clickedButton && clickedButton.DataContext is Services srv)
            {
                NavigationService.Navigate(new AppointmentPage(srv));
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void MasterButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button clickedButton)
            {
                ListBoxItem listBoxItem = (ListBoxItem)MasterListBox.ContainerFromElement(clickedButton);

                if (listBoxItem?.Content is MasterCardItem cardItem)
                {
                    NavigationService.Navigate(new MasterPage(cardItem.Master));
                }
            }
        }
    }
}
