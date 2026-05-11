using pr3.Models;
using pr3.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace pr3
{
    public partial class autho : Page
    {
        private int click = 0;
        private int failedAttempts = 0;
        private DispatcherTimer lockTimer;
        private int remainingSeconds = 0;
        private bool isLocked = false;

        private static Users currentUser = null;
        private EmailService _emailService;
        private Users _pendingTwoFactorUser;
        private bool _isTwoFactorPending = false;

        public static Users CurrentUser
        {
            get { return currentUser; }
            set { currentUser = value; }
        }

        public autho()
        {
            InitializeComponent();

            lockTimer = new DispatcherTimer();
            lockTimer.Interval = TimeSpan.FromSeconds(1);
            lockTimer.Tick += LockTimer_Tick;

            _emailService = new EmailService();

            ResetUI();
        }

        private void ResetUI()
        {
            tblCaptcha.Visibility = Visibility.Collapsed;
            tbCaptcha.Visibility = Visibility.Collapsed;
            tbTimer.Visibility = Visibility.Collapsed;
            tbTimer.Text = "";
            UnlockControls();
            click = 0;
            isLocked = false;
            _isTwoFactorPending = false;
            _pendingTwoFactorUser = null;
            twoFactorPanel.Visibility = Visibility.Collapsed;
            tbStatus.Text = "";

            tbLogin.Visibility = Visibility.Visible;
            tbPassword.Visibility = Visibility.Visible;
            btnEnter.Visibility = Visibility.Visible;
            btnEnterGuest.Visibility = Visibility.Visible;
            btnForgotPassword.Visibility = Visibility.Visible;
        }

        private void LockTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;
            if (remainingSeconds > 0)
            {
                tbTimer.Text = $"Осталось до разблокировки: {remainingSeconds} сек";
            }
            else
            {
                UnlockControls();
                lockTimer.Stop();
                tbTimer.Visibility = Visibility.Collapsed;
                isLocked = false;
                MessageBox.Show("Окно разблокировано. Попробуйте снова.");
            }
        }

        private void LockControls()
        {
            isLocked = true;
            tbLogin.IsEnabled = false;
            tbPassword.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnEnterGuest.IsEnabled = false;
            btnForgotPassword.IsEnabled = false;

            if (tbCaptcha.Visibility == Visibility.Visible)
            {
                tbCaptcha.IsEnabled = false;
            }

            tbTimer.Visibility = Visibility.Visible;
            remainingSeconds = 10;
            tbTimer.Text = $"Осталось до разблокировки: {remainingSeconds} сек";
            lockTimer.Start();
        }

        private void UnlockControls()
        {
            isLocked = false;
            tbLogin.IsEnabled = true;
            tbPassword.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnEnterGuest.IsEnabled = true;
            btnForgotPassword.IsEnabled = true;

            if (tbCaptcha.Visibility == Visibility.Visible)
            {
                tbCaptcha.IsEnabled = true;
            }

            tbTimer.Visibility = Visibility.Collapsed;
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            if (isLocked)
            {
                MessageBox.Show("Окно заблокировано. Подождите...");
                return;
            }

            if (NavigationService != null)
            {
                currentUser = null;
                NavigationService.Navigate(new ClientPage());
            }
        }

        private void GenerateCaptcha()
        {
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;

            string captchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = captchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
            tblCaptcha.Foreground = Brushes.Red;
            tbCaptcha.Text = "";
        }

        private void btnForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            if (isLocked)
            {
                MessageBox.Show("Окно заблокировано. Подождите...");
                return;
            }

            var resetWindow = new ResetPasswordWindow();
            resetWindow.Owner = Window.GetWindow(this);
            resetWindow.ShowDialog();
        }

        private async void btnVerify2FA_Click(object sender, RoutedEventArgs e)
        {
            string enteredCode = tbTwoFactorCode.Text.Trim();

            if (string.IsNullOrEmpty(enteredCode))
            {
                ShowStatus("Введите код из письма", false);
                return;
            }

            if (_pendingTwoFactorUser == null)
            {
                ShowStatus("Ошибка сессии. Попробуйте войти снова", false);
                ResetTwoFactorUI();
                return;
            }

            if (CodeService.VerifyTwoFactorCode(_pendingTwoFactorUser.Email, enteredCode))
            {
                if (chkDisable2FA.IsChecked == true)
                {
                    using (var db = new pz4Entities1())
                    {
                        var user = db.Users.Find(_pendingTwoFactorUser.Id);
                        if (user != null)
                        {
                            user.IsTwoFactorEnabled = false;
                            db.SaveChanges();
                            _pendingTwoFactorUser.IsTwoFactorEnabled = false;
                        }
                    }
                    ShowStatus("Двухфакторная аутентификация отключена", true);
                }

                ShowStatus("Код подтвержден! Выполняется вход...", true);

                string greeting = GetUserGreeting(_pendingTwoFactorUser);
                MessageBox.Show($"{greeting}\nВы вошли как: {_pendingTwoFactorUser.Role}");

                failedAttempts = 0;
                currentUser = _pendingTwoFactorUser;

                ResetTwoFactorUI();
                ResetUI();

                NavigationService?.Navigate(new ClientPage());
                _pendingTwoFactorUser = null;
            }
            else
            {
                ShowStatus("Неверный или просроченный код", false);
                tbTwoFactorCode.Clear();
                tbTwoFactorCode.Focus();
            }
        }

        private void btnCancel2FA_Click(object sender, RoutedEventArgs e)
        {
            ResetTwoFactorUI();
            ShowStatus("Вход отменен", false);
            _pendingTwoFactorUser = null;
            tbLogin.Clear();
            tbPassword.Password = "";
        }

        private void ShowTwoFactorUI(bool show)
        {
            twoFactorPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;

            tbLogin.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
            tbPassword.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
            btnEnter.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
            btnEnterGuest.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
            btnForgotPassword.Visibility = show ? Visibility.Collapsed : Visibility.Visible;

            if (show)
            {
                tbTwoFactorCode.Clear();
                tbTwoFactorCode.Focus();
                chkDisable2FA.IsChecked = false;
            }
        }

        private void ResetTwoFactorUI()
        {
            _isTwoFactorPending = false;
            ShowTwoFactorUI(false);
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            tbStatus.Text = message;
            tbStatus.Foreground = isSuccess ? Brushes.Green : Brushes.Red;
        }

        private async void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (isLocked)
            {
                MessageBox.Show("Окно заблокировано. Подождите...");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbLogin.Text) ||
                string.IsNullOrWhiteSpace(tbPassword.Password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            click++;
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Password.Trim();

            var user = AuthenticateUser(login, password);

            if (user != null)
            {
                if (IsEmployee(user.Role) && !CheckEmployeeAccess(DateTime.Now))
                {
                    MessageBox.Show($"Доступ разрешен только в рабочее время (10:00 - 19:00).\nТекущее время: {DateTime.Now:HH:mm}");

                    failedAttempts++;
                    if (failedAttempts >= 3)
                    {
                        MessageBox.Show("Превышено количество попыток входа. Окно заблокировано на 10 секунд.");
                        LockControls();
                        return;
                    }

                    GenerateCaptcha();
                    tbPassword.Password = "";
                    return;
                }

                // Проверка 2FA
                if (user.IsTwoFactorEnabled && !_isTwoFactorPending)
                {
                    if (string.IsNullOrEmpty(user.Email))
                    {
                        MessageBox.Show("У вашей учетной записи не указан email. Обратитесь к администратору.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string generatedCode = CodeService.Generate4DigitCode();
                    CodeService.SaveTwoFactorCode(user.Email, generatedCode);

                    bool sent = await _emailService.SendVerificationCodeAsync(
                        user.Email,
                        generatedCode,
                        "двухфакторной аутентификации"
                    );

                    if (sent)
                    {
                        _pendingTwoFactorUser = user;
                        _isTwoFactorPending = true;
                        ShowTwoFactorUI(true);
                        ShowStatus($"Код отправлен на {MaskEmail(user.Email)}", true);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось отправить код подтверждения.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    return;
                }

                string greeting = GetUserGreeting(user);
                MessageBox.Show($"{greeting}\nВы вошли как: {user.Role}");

                failedAttempts = 0;
                currentUser = user;
                NavigationService?.Navigate(new ClientPage());
                ResetUI();
            }
            else
            {
                failedAttempts++;

                if (failedAttempts >= 3)
                {
                    MessageBox.Show("Превышено количество попыток входа. Окно заблокировано на 10 секунд.");
                    LockControls();
                    return;
                }

                MessageBox.Show("Неверный логин или пароль!");
                GenerateCaptcha();
                tbPassword.Password = "";
            }
        }

        private string GetUserGreeting(Users user)
        {
            string greeting = GetGreetingByTime(DateTime.Now);
            string timeOfDay = GetTimeOfDayStrict(DateTime.Now);
            string userName = user.Login;
            return $"{greeting}, {userName}!\nСейчас {timeOfDay.ToLower()}.";
        }

        private string GetGreetingByTime(DateTime currentTime)
        {
            string timeOfDay = GetTimeOfDayStrict(currentTime);
            switch (timeOfDay)
            {
                case "Утро": return "Доброе утро";
                case "День": return "Добрый день";
                case "Вечер": return "Добрый вечер";
                default: return "Привет";
            }
        }

        private string GetTimeOfDayStrict(DateTime currentTime)
        {
            int hour = currentTime.Hour;
            int minute = currentTime.Minute;

            if ((hour == 10 && minute >= 0) || hour == 11 || (hour == 12 && minute == 0))
                return "Утро";
            else if ((hour == 12 && minute >= 1) || (hour >= 13 && hour <= 16) || (hour == 17 && minute == 0))
                return "День";
            else if ((hour == 17 && minute >= 1) || hour == 18 || (hour == 19 && minute == 0))
                return "Вечер";
            else
                return "Ночь";
        }

        private bool CheckEmployeeAccess(DateTime currentTime)
        {
            int hour = currentTime.Hour;
            return (hour >= 10 && hour <= 19);
        }

        private bool IsEmployee(string roleName)
        {
            if (string.IsNullOrEmpty(roleName)) return false;
            string[] employeeRoles = { "Сотрудник", "Менеджер", "Администратор", "Официант", "Повар" };
            return employeeRoles.Contains(roleName);
        }

        private Users AuthenticateUser(string login, string password)
        {
            try
            {
                string hashedPassword = Hash.HashPassword(password);

                using (pz4Entities1 db = new pz4Entities1())
                {
                    // Ищем по логину ИЛИ по email
                    Users user = db.Users.FirstOrDefault(u => u.Login == login || u.Email == login);

                    if (user == null)
                    {
                        Console.WriteLine("Пользователь не найден");
                        return null;
                    }

                    if (string.Equals(user.PasswordHash, hashedPassword, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Успешный вход! Роль: " + user.Role);
                        return user;
                    }
                    else
                    {
                        Console.WriteLine("Неверный пароль");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подключении к БД: " + ex.Message);
                return null;
            }
        }

        private string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains('@'))
                return email;

            string[] parts = email.Split('@');
            string local = parts[0];
            string masked = local.Length <= 2 ? "***" :
                local.Substring(0, 2) + new string('*', local.Length - 2);

            return masked + "@" + parts[1];
        }
    }
}