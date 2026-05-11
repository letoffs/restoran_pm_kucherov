using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using pr3.Models;
using pr3.Services;

namespace pr3
{
    public partial class ResetPasswordWindow : Window
    {
        private readonly pz4Entities1 _context;
        private readonly EmailService _emailService;
        private Users _foundUser;

        public ResetPasswordWindow()
        {
            InitializeComponent();
            _context = new pz4Entities1();
            _emailService = new EmailService();

            btnSendCode.Click += BtnSendCode_Click;
            btnVerifyCode.Click += BtnVerifyCode_Click;
            btnResendCode.Click += BtnResendCode_Click;
            btnResetPassword.Click += BtnResetPassword_Click;
            btnBack.Click += BtnBack_Click;
        }

        private async void BtnSendCode_Click(object sender, RoutedEventArgs e)
        {
            string input = txtLoginOrEmail.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                ShowStatus("Введите логин", false);
                return;
            }

            _foundUser = _context.Users.FirstOrDefault(u => u.Login == input);

            if (_foundUser == null)
            {
                ShowStatus("Пользователь не найден", false);
                return;
            }

            if (string.IsNullOrEmpty(_foundUser.Email))
            {
                ShowStatus("У пользователя не указан email. Обратитесь к администратору.", false);
                return;
            }

            string generatedCode = CodeService.Generate4DigitCode();
            CodeService.SaveResetCode(_foundUser.Email, generatedCode);

            bool sent = await _emailService.SendVerificationCodeAsync(
                _foundUser.Email,
                generatedCode,
                "сброса пароля"
            );

            if (sent)
            {
                ShowStatus("Код отправлен на " + MaskEmail(_foundUser.Email), true);
                ShowStep(2);
                txtCode.Focus();
            }
            else
            {
                ShowStatus("Ошибка отправки кода", false);
            }
        }

        private void BtnVerifyCode_Click(object sender, RoutedEventArgs e)
        {
            string enteredCode = txtCode.Text.Trim();

            if (string.IsNullOrEmpty(enteredCode))
            {
                ShowStatus("Введите код", false);
                return;
            }

            if (CodeService.VerifyResetCode(_foundUser.Email, enteredCode))
            {
                ShowStatus("Код подтвержден!", true);
                ShowStep(3);
                txtNewPassword.Focus();
            }
            else
            {
                ShowStatus("Неверный или просроченный код", false);
                txtCode.Clear();
                txtCode.Focus();
            }
        }

        private async void BtnResendCode_Click(object sender, RoutedEventArgs e)
        {
            if (_foundUser == null) return;

            string generatedCode = CodeService.Generate4DigitCode();
            CodeService.SaveResetCode(_foundUser.Email, generatedCode);

            bool sent = await _emailService.SendVerificationCodeAsync(
                _foundUser.Email,
                generatedCode,
                "сброса пароля"
            );

            if (sent)
            {
                ShowStatus("Код отправлен повторно!", true);
                txtCode.Clear();
                txtCode.Focus();
            }
            else
            {
                ShowStatus("Ошибка повторной отправки", false);
            }
        }

        private void BtnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = txtNewPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (string.IsNullOrEmpty(newPassword))
            {
                ShowStatus("Введите новый пароль", false);
                return;
            }

            if (newPassword.Length < 4)
            {
                ShowStatus("Пароль должен быть не менее 4 символов", false);
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowStatus("Пароли не совпадают", false);
                return;
            }

            string newHash = Hash.HashPassword(newPassword);
            _foundUser.PasswordHash = newHash;
            _context.SaveChanges();

            MessageBox.Show("Пароль успешно изменен!", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (step3Panel.Visibility == Visibility.Visible)
            {
                ShowStep(2);
                txtCode.Focus();
            }
            else if (step2Panel.Visibility == Visibility.Visible)
            {
                ShowStep(1);
                txtLoginOrEmail.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void ShowStep(int step)
        {
            step1Panel.Visibility = step == 1 ? Visibility.Visible : Visibility.Collapsed;
            step2Panel.Visibility = step == 2 ? Visibility.Visible : Visibility.Collapsed;
            step3Panel.Visibility = step == 3 ? Visibility.Visible : Visibility.Collapsed;
            txtStatus.Text = "";
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            txtStatus.Text = message;
            txtStatus.Foreground = isSuccess ? Brushes.Green : Brushes.Red;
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