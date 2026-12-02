using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP423_Marinin_SPA.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        CurData user = NavigationData.CurrentData as CurData;
        public ProductsPage()
        {
            InitializeComponent();

            List<Products> products = Core.Context.Products.ToList();

            ProductListBox.ItemsSource = products;

            List<string> TypeSorts = Core.Context.ProductTypes.Select(pt => pt.Name).ToList();

            List<string> ManufacturerSorts = Core.Context.Manufacturers.Select(pt => pt.Name).ToList();

            TypeSorts.Insert(0, "Пусто");

            ManufacturerSorts.Insert(0, "Пусто");

            TypeSortBox.ItemsSource = TypeSorts;

            ManufacturerSortBox.ItemsSource = ManufacturerSorts;

            TypeSortBox.SelectedIndex = 0;

            ManufacturerSortBox.SelectedIndex = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if ((NavigationData.CurrentData as CurData).Type == 1)
            {
                Button clickedButton = sender as Button;
                ListBoxItem listBoxItem = (ListBoxItem)ProductListBox.ContainerFromElement(clickedButton);

                if (listBoxItem != null)
                {
                    Products dataItem = listBoxItem.Content as Products;

                    if (dataItem == null) return;

                    if (dataItem.Stock <= 0)
                    {
                        MessageBox.Show($"Товара «{dataItem.Name}» нет в наличии.",
                            "Нет в наличии", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var cartEntity = Core.Context.Cart.FirstOrDefault(c => c.UserID == user.ID);
                    if (cartEntity == null)
                    {
                        cartEntity = new Cart { UserID = user.ID };
                        Core.Context.Cart.Add(cartEntity);
                        Core.Context.SaveChanges();
                    }

                    int inCart = Core.Context.ProductsCart
                        .Count(pc => pc.CartID == cartEntity.CartID && pc.ProductID == dataItem.ProductID);

                    if (inCart >= dataItem.Stock)
                    {
                        MessageBox.Show(
                            $"В корзине уже {inCart} шт. товара «{dataItem.Name}», а на складе только {dataItem.Stock} шт.\n" +
                            "Добавить больше нельзя.",
                            "Недостаточно товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Core.Context.ProductsCart.Add(new ProductsCart
                    {
                        CartID = cartEntity.CartID,
                        ProductID = dataItem.ProductID
                    });
                    Core.Context.SaveChanges();
                }
            }
            else
            {
                MessageBox.Show("Только зарегистрированные клиенты могут пользоваться корзиной.");
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SortProducts();
            List<Products> newsrc = new List<Products>();
            foreach(Products p in ProductListBox.Items)
            {
                newsrc.Add(p);
            }
            if (SearchBox.Text.Length != 0)
            {
                ProductListBox.ItemsSource = newsrc.Where(p => p.Name.ToLower().Contains(SearchBox.Text.ToLower()));
            }
            else ProductListBox.ItemsSource = newsrc;
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            if((NavigationData.CurrentData as CurData).Type == 1)
            {
                NavigationService.Navigate(new CartPage());
            }
            else
            {
                MessageBox.Show("Только зарегистрированные клиенты могут пользоваться коризной.");
            }
        }

        private void TypeSortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortProducts();
        }

        private void ManufacturerSortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortProducts();
        }

        private void SortProducts()
        {
            List<Products> newsource = Core.Context.Products.ToList();
            if (TypeSortBox.SelectedIndex == 0 && ManufacturerSortBox.SelectedIndex == 0)
            {
                ProductListBox.ItemsSource = Core.Context.Products.ToList();
            }
            else if (TypeSortBox.SelectedIndex != 0 && ManufacturerSortBox.SelectedIndex == 0)
            {
                ProductListBox.ItemsSource = Core.Context.Products.Where(u => u.ProductTypes.Name == TypeSortBox.SelectedItem).ToList();
            }
            else if (TypeSortBox.SelectedIndex == 0 && ManufacturerSortBox.SelectedIndex != 0)
            {
                ProductListBox.ItemsSource = Core.Context.Products.Where(u => u.Manufacturers.Name == ManufacturerSortBox.SelectedItem).ToList();
            }
            else if (TypeSortBox.SelectedIndex != 0 && ManufacturerSortBox.SelectedIndex != 0)
            {
                ProductListBox.ItemsSource = Core.Context.Products.Where(u => u.Manufacturers.Name == ManufacturerSortBox.SelectedItem && u.ProductTypes.Name == TypeSortBox.SelectedItem).ToList();
            }
        }
    }
}
