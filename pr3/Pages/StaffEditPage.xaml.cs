using Microsoft.Win32;
using pr3.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pr3.Pages
{
    public partial class StaffEditPage : Page
    {
        private pz4Entities1 db;
        private Staff currentStaff;
        private bool isEditMode;
        private byte[] photoData;

        public StaffEditPage(int? staffId = null)
        {
            InitializeComponent();
            db = new pz4Entities1();

            if (staffId.HasValue)
            {
                currentStaff = db.Staff.Find(staffId.Value);
                isEditMode = true;
            }
            else
            {
                currentStaff = new Staff();
                isEditMode = false;
            }

            LoadRestaurants();
            LoadStaffData();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (autho.CurrentUser?.Role != "Администратор")
            {
                MessageBox.Show("У вас нет прав для доступа к этой странице!");
                NavigationService?.GoBack();
            }
        }

        private void LoadRestaurants()
        {
            try
            {
                var restaurants = db.Restaurants.ToList();
                cbRestaurant.ItemsSource = restaurants;
                cbRestaurant.DisplayMemberPath = "name";
                cbRestaurant.SelectedValuePath = "restaurant_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ресторанов: {ex.Message}");
            }
        }

        private void LoadStaffData()
        {
            tbTitle.Text = isEditMode ? "Редактирование сотрудника" : "Добавление сотрудника";

            if (isEditMode && currentStaff != null)
            {
                tbLastName.Text = currentStaff.last_name;
                tbFirstName.Text = currentStaff.first_name;
                tbPhone.Text = currentStaff.phone_number;
                dpHireDate.SelectedDate = currentStaff.hire_date;

                foreach (ComboBoxItem item in cbPosition.Items)
                {
                    if (item.Content.ToString() == currentStaff.position)
                    {
                        cbPosition.SelectedItem = item;
                        break;
                    }
                }

                if (currentStaff.photo_data != null && currentStaff.photo_data.Length > 0)
                {
                    photoData = currentStaff.photo_data;
                    LoadPhotoFromBytes(photoData);
                }
            }
            else
            {
                dpHireDate.SelectedDate = DateTime.Today;
            }
        }

        private void LoadPhotoFromBytes(byte[] photoBytes)
        {
            try
            {
                using (var stream = new MemoryStream(photoBytes))
                {
                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    imgPhoto.Source = bitmap;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отображения фото: {ex.Message}");
            }
        }

        private void btnUploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png) | *.jpg; *.jpeg; *.png";
            openFileDialog.Title = "Выберите фото сотрудника";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    photoData = File.ReadAllBytes(openFileDialog.FileName);

                    if (photoData.Length > 5 * 1024 * 1024)
                    {
                        MessageBox.Show("Фото слишком большое! Максимальный размер 5 МБ.");
                        photoData = null;
                        return;
                    }

                    currentStaff.photo_data = photoData;

                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(openFileDialog.FileName);
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    imgPhoto.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки фото: {ex.Message}");
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbLastName.Text))
                {
                    MessageBox.Show("Введите фамилию!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbFirstName.Text))
                {
                    MessageBox.Show("Введите имя!");
                    return;
                }

                if (cbPosition.SelectedItem == null)
                {
                    MessageBox.Show("Выберите должность!");
                    return;
                }

                if (cbRestaurant.SelectedItem == null)
                {
                    MessageBox.Show("Выберите ресторан!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbPhone.Text))
                {
                    MessageBox.Show("Введите телефон!");
                    return;
                }

                if (dpHireDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату найма!");
                    return;
                }

                int? restaurantId = null;
                if (cbRestaurant.SelectedItem is Restaurants selectedRestaurant)
                {
                    restaurantId = selectedRestaurant.restaurant_id;
                }

                currentStaff.last_name = tbLastName.Text.Trim();
                currentStaff.first_name = tbFirstName.Text.Trim();
                currentStaff.position = (cbPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
                currentStaff.phone_number = tbPhone.Text.Trim();

                if (restaurantId.HasValue)
                {
                    currentStaff.restaurant_id = restaurantId.Value;
                }
                else
                {
                    currentStaff.restaurant_id = 0;
                }

                if (dpHireDate.SelectedDate.HasValue)
                {
                    currentStaff.hire_date = dpHireDate.SelectedDate.Value;
                }

                if (photoData != null && currentStaff.photo_data == null)
                {
                    currentStaff.photo_data = photoData;
                }

                if (currentStaff.restaurant_id != 0)
                {
                    cbRestaurant.SelectedValue = currentStaff.restaurant_id;
                }

                if (isEditMode)
                {
                    db.Entry(currentStaff).State = EntityState.Modified;
                }
                else
                {
                    db.Staff.Add(currentStaff);
                }

                db.SaveChanges();

                MessageBox.Show(isEditMode ? "Данные обновлены!" : "Сотрудник добавлен!");
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}