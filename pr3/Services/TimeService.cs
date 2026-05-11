using System;

namespace pr3.Services
{
    public static class TimeService
    {
        /// <summary>
        /// Получает приветствие в зависимости от времени суток
        /// </summary>
        public static string GetGreeting(DateTime currentTime)
        {
            int hour = currentTime.Hour;

            if (hour >= 10 && hour < 12)
                return "Доброе утро";
            else if (hour >= 12 && hour <= 17)
                return "Добрый день";
            else if (hour > 17 && hour <= 19)
                return "Добрый вечер";
            else if (hour > 19 && hour < 22)
                return "Добрый вечер";
            else
                return "Доброй ночи";
        }

        /// <summary>
        /// Проверяет, доступен ли вход для сотрудника в рабочее время
        /// </summary>
        public static bool IsWorkingHours(DateTime currentTime)
        {
            int hour = currentTime.Hour;
            int minute = currentTime.Minute;

            // Время с 10:00 до 19:00 включительно
            if (hour > 10 && hour < 19)
                return true;

            // Ровно 10:00
            if (hour == 10 && minute >= 0)
                return true;

            // До 19:00 включительно (ровно 19:00)
            if (hour == 19 && minute == 0)
                return true;

            return false;
        }

        /// <summary>
        /// Получает текстовое описание времени суток
        /// </summary>
        public static string GetTimeOfDay(DateTime currentTime)
        {
            int hour = currentTime.Hour;

            if (hour >= 10 && hour < 12)
                return "Утро";
            else if (hour >= 12 && hour <= 17)
                return "День";
            else if (hour > 17 && hour <= 19)
                return "Вечер";
            else if (hour > 19 && hour < 22)
                return "Вечер";
            else
                return "Ночь";
        }

        /// <summary>
        /// Получает время суток по диапазонам из задания
        /// </summary>
        public static string GetTimeOfDayStrict(DateTime currentTime)
        {
            int hour = currentTime.Hour;
            int minute = currentTime.Minute;

            // 10.00-12.00 – Утро
            if (hour == 10 && minute >= 0 ||
                hour == 11 ||
                hour == 12 && minute == 0)
                return "Утро";

            // 12.01-17.00 – День
            else if (hour == 12 && minute >= 1 ||
                     hour >= 13 && hour <= 16 ||
                     hour == 17 && minute == 0)
                return "День";

            // 17.01-19.00 – Вечер
            else if (hour == 17 && minute >= 1 ||
                     hour == 18 ||
                     hour == 19 && minute == 0)
                return "Вечер";

            else
                return "Ночь";
        }
    }
}