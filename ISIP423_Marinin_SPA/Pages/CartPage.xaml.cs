using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP423_Marinin_SPA.Pages
{
    public partial class CartPage : Page
    {
        private Cart cart;
        private List<CartItem> cartItems = new List<CartItem>();

        public CartPage()
        {
            InitializeComponent();

            var curdata = NavigationData.CurrentData as CurData;
            Users user = Core.Context.Users.ToList()[curdata.ID - 1];
            this.DataContext = user;

            // Гарантируем, что корзина существует
            cart = Core.Context.Cart.FirstOrDefault(c => c.UserID == user.UserID);
            if (cart == null)
            {
                cart = new Cart { UserID = user.UserID };
                Core.Context.Cart.Add(cart);
                Core.Context.SaveChanges();
            }

            ResetCart();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as CartItem;
            if (item == null) return;

            var entries = Core.Context.ProductsCart
                .Where(pc => pc.CartID == cart.CartID && pc.ProductID == item.ProductID)
                .ToList();

            if (entries.Count > 0)
            {
                Core.Context.ProductsCart.RemoveRange(entries);
                Core.Context.SaveChanges();
                ResetCart();
            }
        }

        private void IncreaseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as CartItem;
            if (item == null) return;

            if (item.Quantity >= item.Stock)
            {
                MessageBox.Show(
                    $"Товара «{item.Name}» на складе только {item.Stock} шт.\n" +
                    $"В корзине уже {item.Quantity} шт. Добавить больше нельзя.",
                    "Недостаточно товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Core.Context.ProductsCart.Add(new ProductsCart
            {
                CartID = cart.CartID,
                ProductID = item.ProductID
            });
            Core.Context.SaveChanges();
            ResetCart();
        }

        private void DecreaseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as CartItem;
            if (item == null) return;

            var entry = Core.Context.ProductsCart
                .FirstOrDefault(pc => pc.CartID == cart.CartID && pc.ProductID == item.ProductID);

            if (entry != null)
            {
                Core.Context.ProductsCart.Remove(entry);
                Core.Context.SaveChanges();
                ResetCart();
            }
        }

        private void ResetCart()
        {
            // Группируем позиции корзины по товару
            var grouped = Core.Context.ProductsCart
                .Where(pc => pc.CartID == cart.CartID)
                .GroupBy(pc => pc.ProductID)
                .Select(g => new { Product = g.FirstOrDefault().Products, Quantity = g.Count() })
                .ToList();

            cartItems = grouped.Select(g => new CartItem
            {
                ProductID = g.Product.ProductID,
                Name = g.Product.Name,
                Description = g.Product.Description,
                Price = g.Product.Price,
                FinalPrice = g.Product.FinalPrice,
                Sale = g.Product.Sale,
                ImagePath = g.Product.ImagePath,
                Stock = g.Product.Stock,
                Quantity = g.Quantity,
                TotalPrice = Convert.ToDouble(g.Product.FinalPrice) * g.Quantity
            }).ToList();

            double summ = cartItems.Sum(i => i.TotalPrice);
            CartListBox.ItemsSource = cartItems;
            Price.Text = "Итоговая цена: " + summ + " Руб.";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка складских остатков перед оформлением
            var shortages = cartItems.Where(i => i.Quantity > i.Stock).ToList();
            if (shortages.Any())
            {
                var msg = "Невозможно оформить заказ, недостаточно товара на складе:\n" +
                          string.Join("\n", shortages.Select(s =>
                              $"• «{s.Name}»: в корзине {s.Quantity}, на складе {s.Stock}"));
                MessageBox.Show(msg, "Недостаточно товара",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Внимание: списание остатков (Stock -= Quantity) должно происходить
            // внутри PaymentWindow при успешном создании заказа.
            PaymentWindow win = new PaymentWindow(cart);
            win.Show();
        }
    }

    /// <summary>Модель для отображения сгруппированной позиции корзины.</summary>
    public class CartItem
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public object FinalPrice { get; set; }
        public double Sale { get; set; }
        public string ImagePath { get; set; }
        public int Stock { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
    }
}