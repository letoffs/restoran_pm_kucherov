using System;
using System.Threading.Tasks;
using System.Windows;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace pr3.Services
{
    public class EmailService
    {
        private readonly string _smtpServer = "smtp.yandex.ru";
        private readonly int _smtpPort = 587;
        private readonly string _smtpUsername = "avalargo@yandex.ru";
        private readonly string _smtpPassword = "htfzskmzhwygvjek";

        public async Task<bool> SendVerificationCodeAsync(string toEmail, string code, string purpose = "подтверждения")
        {
            try
            {
                // Создаем сообщение
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Ресторан Система", _smtpUsername));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = $"Код {purpose} - {code}";
                message.Body = new TextPart("plain")
                {
                    Text = $"Ваш код подтверждения: {code}\n\nКод действителен в течение 5 минут.\n\nЕсли вы не запрашивали код, проигнорируйте это письмо."
                };

                // Отправляем
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_smtpUsername, _smtpPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);

                    MessageBox.Show($"✅ Письмо с кодом отправлено на {toEmail}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public async Task<bool> SendPasswordChangedNotificationAsync(string toEmail, string username)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Ресторан Система", _smtpUsername));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = "Пароль успешно изменен";
                message.Body = new TextPart("plain")
                {
                    Text = $"Здравствуйте, {username}!\n\nВаш пароль был успешно изменен.\n\nВремя: {DateTime.Now:dd.MM.yyyy HH:mm}\n\nЕсли это были не вы, свяжитесь с администрацией."
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_smtpUsername, _smtpPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}