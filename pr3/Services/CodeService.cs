using System;
using System.Collections.Generic;

namespace pr3.Services
{
    public static class CodeService
    {
        private static readonly Random _random = new Random();

        private class ResetCodeData
        {
            public string Code { get; set; }
            public DateTime Expiry { get; set; }
        }

        private class TwoFactorCodeData
        {
            public string Code { get; set; }
            public DateTime Expiry { get; set; }
        }

        private static readonly Dictionary<string, ResetCodeData> _resetCodes = new Dictionary<string, ResetCodeData>();
        private static readonly Dictionary<string, TwoFactorCodeData> _twoFactorCodes = new Dictionary<string, TwoFactorCodeData>();

        public static string Generate4DigitCode()
        {
            return _random.Next(1000, 9999).ToString();
        }

        public static void SaveResetCode(string email, string code)
        {
            _resetCodes[email] = new ResetCodeData { Code = code, Expiry = DateTime.Now.AddMinutes(5) };
        }

        public static bool VerifyResetCode(string email, string code)
        {
            if (_resetCodes.ContainsKey(email))
            {
                var record = _resetCodes[email];
                if (record.Code == code && record.Expiry > DateTime.Now)
                {
                    _resetCodes.Remove(email);
                    return true;
                }
            }
            return false;
        }

        public static void SaveTwoFactorCode(string email, string code)
        {
            _twoFactorCodes[email] = new TwoFactorCodeData { Code = code, Expiry = DateTime.Now.AddMinutes(5) };
        }

        public static bool VerifyTwoFactorCode(string email, string code)
        {
            if (_twoFactorCodes.ContainsKey(email))
            {
                var record = _twoFactorCodes[email];
                if (record.Code == code && record.Expiry > DateTime.Now)
                {
                    _twoFactorCodes.Remove(email);
                    return true;
                }
            }
            return false;
        }

        public static bool HasActiveCode(string email)
        {
            return _resetCodes.ContainsKey(email) || _twoFactorCodes.ContainsKey(email);
        }

        public static void CleanExpiredCodes()
        {
            var now = DateTime.Now;
            var resetKeysToRemove = new List<string>();
            var twoFactorKeysToRemove = new List<string>();

            foreach (var key in _resetCodes.Keys)
            {
                if (_resetCodes[key].Expiry < now)
                    resetKeysToRemove.Add(key);
            }

            foreach (var key in _twoFactorCodes.Keys)
            {
                if (_twoFactorCodes[key].Expiry < now)
                    twoFactorKeysToRemove.Add(key);
            }

            foreach (var key in resetKeysToRemove)
                _resetCodes.Remove(key);

            foreach (var key in twoFactorKeysToRemove)
                _twoFactorCodes.Remove(key);
        }
    }
}