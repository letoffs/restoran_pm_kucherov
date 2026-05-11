using pr3.Models;
using pr3.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pr3
{
    public partial class ClientPage : Page
    {
        private pz4Entities1 db;
        private List<Menu_Items> allMenuItems;
        private OrderCart cart;  // Корзина заказов

        // Хранилище корзины для разных пользователей
        private static Dictionary<string, OrderCart> userCarts = new Dictionary<string, OrderCart>();

        public ClientPage()
        {
            InitializeComponent();
            db = new pz4Entities1();
            allMenuItems = new List<Menu_Items>();

            // Инициализация корзины для текущего пользователя
            InitializeCart();
        }

        /// <summary>
        /// Инициализация корзины для текущего пользователя
        /// </summary>
        private void InitializeCart()
        {
            string userKey = GetUserKey();

            if (userCarts.ContainsKey(userKey))
            {
                cart = userCarts[userKey];
            }
            else
            {
                cart = new OrderCart();
                userCarts[userKey] = cart;
            }

            UpdateCartUI();
        }

        /// <summary>
        /// Получение ключа пользователя для изоляции корзин
        /// </summary>
        private string GetUserKey()
        {
            var user = autho.CurrentUser;
            if (user != null)
            {
                return $"user_{user.Id}";
            }
            else
            {
                return $"guest_{System.Diagnostics.Process.GetCurrentProcess().SessionId}";
            }
        }

        /// <summary>
        /// Сохранение корзины
        /// </summary>
        private void SaveCart()
        {
            string userKey = GetUserKey();
            userCarts[userKey] = cart;
        }

        /// <summary>
        /// Обновление отображения корзины в UI
        /// </summary>
        private void UpdateCartUI()
        {
            // Обновляем список товаров
            lvCart.ItemsSource = null;
            lvCart.ItemsSource = cart.Items;

            // Обновляем количество позиций
            tbCartCount.Text = $"Позиций: {cart.ItemCount}";

            // Обновляем общую сумму
            tbTotalAmount.Text = $"{cart.TotalAmount:N2} ₽";

            // Сохраняем корзину
            SaveCart();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadMenuItems();
                UpdateUserInfo();
                UpdateNavigationButtons();
                UpdateCartUI();  // Обновляем корзину
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
                MessageBox.Show($"Ошибка загрузки страницы: {ex.Message}");
            }
        }

        private void LoadMenuItems()
        {
            try
            {
                allMenuItems = db.Menu_Items
                    .Where(m => m.is_available == true)
                    .OrderBy(m => m.category_id)
                    .ToList();

                if (allMenuItems == null || !allMenuItems.Any())
                {
                    allMenuItems = new List<Menu_Items>();
                }

                lvMenuItems.ItemsSource = allMenuItems;
                LoadCategories();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки меню: {ex.Message}");
                allMenuItems = new List<Menu_Items>();
                lvMenuItems.ItemsSource = allMenuItems;
            }
        }

        private void LoadCategories()
        {
            try
            {
                cbCategoryFilter.Items.Clear();

                ComboBoxItem allItem = new ComboBoxItem();
                allItem.Content = "Все";
                allItem.IsSelected = true;
                cbCategoryFilter.Items.Add(allItem);

                var categories = db.Menu_Categories
                    .Where(c => c.name != null)
                    .Select(c => c.name)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                foreach (var cat in categories)
                {
                    if (!string.IsNullOrEmpty(cat))
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Content = cat;
                        cbCategoryFilter.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void UpdateUserInfo()
        {
            try
            {
                var currentUser = autho.CurrentUser;

                if (currentUser != null)
                {
                    userInfoPanel.Visibility = Visibility.Visible;

                    string fullName = !string.IsNullOrEmpty(currentUser.FullName)
                        ? currentUser.FullName
                        : currentUser.Login ?? "Пользователь";

                    string userRole = currentUser.Role ?? "Не указана";

                    tbUserInfo.Text = $"👤 Пользователь: {fullName}\n📋 Роль: {userRole}";

                    string greeting = Services.TimeService.GetGreeting(DateTime.Now);
                    tbTimeInfo.Text = $"{greeting}! {DateTime.Now:HH:mm}";

                    bool isEmployee = IsEmployeeRole(userRole);
                    bool hasAccess = Services.TimeService.IsWorkingHours(DateTime.Now);

                    tbAccessInfo.Text = isEmployee
                        ? (hasAccess ? "✅ Доступ разрешен" : "⛔ Доступ запрещен")
                        : "✅ Гостевой доступ";
                }
                else
                {
                    userInfoPanel.Visibility = Visibility.Visible;
                    tbUserInfo.Text = "👤 Пользователь: Гость";
                    tbTimeInfo.Text = $"🕐 {DateTime.Now:HH:mm}";
                    tbAccessInfo.Text = "✅ Гостевой доступ";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка UpdateUserInfo: {ex.Message}");
            }
        }

        private void UpdateNavigationButtons()
        {
            try
            {
                var currentUser = autho.CurrentUser;
                btnManageStaff.Visibility = Visibility.Collapsed;

                if (currentUser != null && (currentUser.Role == "Администратор" || currentUser.Role == "Менеджер"))
                {
                    btnManageStaff.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка UpdateNavigationButtons: {ex.Message}");
            }
        }

        private bool IsEmployeeRole(string roleName)
        {
            if (string.IsNullOrEmpty(roleName)) return false;

            string[] employeeRoles = {
                "Сотрудник", "Менеджер", "Администратор",
                "Официант", "Повар", "Шеф-повар", "Бариста"
            };
            return employeeRoles.Contains(roleName);
        }

        private void ApplyMenuFilters()
        {
            try
            {
                if (allMenuItems == null)
                {
                    allMenuItems = new List<Menu_Items>();
                }

                if (!allMenuItems.Any())
                {
                    lvMenuItems.ItemsSource = allMenuItems;
                    return;
                }

                IEnumerable<Menu_Items> filtered = allMenuItems;

                // Фильтр по поиску
                if (!string.IsNullOrWhiteSpace(tbSearchDish?.Text))
                {
                    string search = tbSearchDish.Text.Trim().ToLower();
                    filtered = filtered.Where(m =>
                        (m.name != null && m.name.ToLower().Contains(search)) ||
                        (m.description != null && m.description.ToLower().Contains(search)));
                }

                // Фильтр по категории
                if (cbCategoryFilter?.SelectedItem is ComboBoxItem selectedItem)
                {
                    string categoryName = selectedItem.Content?.ToString();
                    if (!string.IsNullOrEmpty(categoryName) && categoryName != "Все")
                    {
                        var category = db.Menu_Categories
                            .FirstOrDefault(c => c.name != null && c.name == categoryName);

                        if (category != null)
                        {
                            filtered = filtered.Where(m => m.category_id == category.category_id);
                        }
                    }
                }

                lvMenuItems.ItemsSource = filtered.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
                lvMenuItems.ItemsSource = allMenuItems ?? new List<Menu_Items>();
            }
        }

        private void tbSearchDish_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyMenuFilters();
        }

        private void cbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyMenuFilters();
        }

        /// <summary>
        /// Добавление блюда в корзину
        /// </summary>
        private void btnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag != null)
                {
                    int menuItemId = (int)btn.Tag;
                    var menuItem = db.Menu_Items.FirstOrDefault(m => m.item_id == menuItemId);

                    if (menuItem != null)
                    {
                        // Добавляем товар в корзину
                        cart.AddItem(menuItem.item_id, menuItem.name, menuItem.price, 1);
                        UpdateCartUI();

                        // Анимация и уведомление
                        MessageBox.Show($"✅ {menuItem.name} добавлено в корзину!\n\n" +
                                       $"Текущая сумма: {cart.TotalAmount:N2} ₽",
                                       "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}");
            }
        }

        /// <summary>
        /// Увеличение количества товара в корзине
        /// </summary>
        private void btnIncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag != null)
                {
                    int itemId = (int)btn.Tag;
                    var item = cart.Items.FirstOrDefault(i => i.ItemId == itemId);
                    if (item != null)
                    {
                        cart.UpdateQuantity(itemId, item.Quantity + 1);
                        UpdateCartUI();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Уменьшение количества товара в корзине
        /// </summary>
        private void btnDecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag != null)
                {
                    int itemId = (int)btn.Tag;
                    var item = cart.Items.FirstOrDefault(i => i.ItemId == itemId);
                    if (item != null)
                    {
                        cart.UpdateQuantity(itemId, item.Quantity - 1);
                        UpdateCartUI();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Удаление товара из корзины
        /// </summary>
        private void btnRemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag != null)
                {
                    int itemId = (int)btn.Tag;
                    var item = cart.Items.FirstOrDefault(i => i.ItemId == itemId);

                    if (item != null)
                    {
                        var result = MessageBox.Show($"Удалить {item.Name} из корзины?",
                            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            cart.RemoveItem(itemId);
                            UpdateCartUI();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Очистка всей корзины
        /// </summary>
        private void btnClearCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cart.Items.Any())
                {
                    var result = MessageBox.Show("Вы уверены, что хотите очистить всю корзину?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        cart.Clear();
                        UpdateCartUI();
                        MessageBox.Show("🗑️ Корзина очищена", "Очищено",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Оформление заказа
        /// </summary>
        private void btnCheckout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!cart.Items.Any())
                {
                    MessageBox.Show("🛒 Корзина пуста!\n\nДобавьте блюда в корзину перед оформлением заказа.",
                        "Корзина пуста", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Формируем сообщение с заказом
                string orderDetails = "═══════════════════════════════════\n";
                orderDetails += "📋 ВАШ ЗАКАЗ:\n";
                orderDetails += "═══════════════════════════════════\n\n";

                foreach (var item in cart.Items)
                {
                    orderDetails += $"  {item.Name}\n";
                    orderDetails += $"  {item.Quantity} x {item.Price:N2} ₽ = {item.Total:N2} ₽\n\n";
                }

                orderDetails += "═══════════════════════════════════\n";
                orderDetails += $"💰 ИТОГО: {cart.TotalAmount:N2} ₽\n";
                orderDetails += "═══════════════════════════════════\n\n";
                orderDetails += "Спасибо за заказ! Ожидайте подтверждения.";

                MessageBox.Show(orderDetails, "✅ ЗАКАЗ ОФОРМЛЕН",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Очищаем корзину после оформления заказа
                cart.Clear();
                UpdateCartUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}");
            }
        }

        private void btnManageStaff_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new StaffListPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода: {ex.Message}");
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из системы?", "Выход",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                autho.CurrentUser = null;
                NavigationService?.Navigate(new autho());
            }
        }
    }
}