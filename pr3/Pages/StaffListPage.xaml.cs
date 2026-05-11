using pr3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pr3.Pages
{
    public partial class StaffListPage : Page
    {
        private pz4Entities1 db;
        private List<Staff> allStaff;

        public StaffListPage()
        {
            InitializeComponent();
            db = new pz4Entities1();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (autho.CurrentUser?.Role != "Администратор")
            {
                MessageBox.Show("У вас нет прав для доступа к этой странице!");
                NavigationService?.GoBack();
                return;
            }

            LoadStaff();
        }

        private void LoadStaff()
        {
            try
            {
                // Очищаем и пересоздаем контекст для свежих данных
                db?.Dispose();
                db = new pz4Entities1();

                allStaff = db.Staff.OrderBy(s => s.last_name).ToList();
                lvStaff.ItemsSource = allStaff;

                // Отладка - проверяем наличие фото
                Console.WriteLine($"\n=== ЗАГРУЖЕНО {allStaff.Count} СОТРУДНИКОВ ===");
                foreach (var staff in allStaff)
                {
                    if (staff.photo_data != null && staff.photo_data.Length > 0)
                    {
                        Console.WriteLine($"✅ {staff.last_name} {staff.first_name} - фото {staff.photo_data.Length} байт");
                    }
                    else
                    {
                        Console.WriteLine($"❌ {staff.last_name} {staff.first_name} - без фото");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (allStaff == null || !allStaff.Any()) return;

                var filtered = allStaff.AsEnumerable();

                // Фильтр по поиску (ФИО)
                if (!string.IsNullOrWhiteSpace(tbSearch.Text))
                {
                    string search = tbSearch.Text.ToLower().Trim();
                    filtered = filtered.Where(s =>
                        (s.last_name ?? "").ToLower().Contains(search) ||
                        (s.first_name ?? "").ToLower().Contains(search) ||
                        ((s.last_name + " " + s.first_name) ?? "").ToLower().Contains(search));
                }

                // Фильтр по должности
                if (cbPositionFilter.SelectedItem is ComboBoxItem selectedItem &&
                    selectedItem.Content.ToString() != "Все")
                {
                    string position = selectedItem.Content.ToString();
                    filtered = filtered.Where(s => s.position == position);
                }

                lvStaff.ItemsSource = filtered.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
            }
        }

        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cbPositionFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void btnAddStaff_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StaffEditPage());
        }

        private void lvStaff_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lvStaff.SelectedItem is Staff selectedStaff)
            {
                NavigationService?.Navigate(new StaffEditPage(selectedStaff.staff_id));
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int staffId)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить сотрудника?",
                                            "Подтверждение",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var staff = db.Staff.Find(staffId);
                        if (staff != null)
                        {
                            db.Staff.Remove(staff);
                            db.SaveChanges();

                            // Перезагружаем данные
                            LoadStaff();

                            MessageBox.Show("Сотрудник успешно удален!", "Успешно",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                    }
                }
            }
        }
    }
}