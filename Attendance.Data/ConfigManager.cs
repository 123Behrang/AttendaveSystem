// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Attendance.Data
{
    public class ConfigManager
    {
        private static ConfigManager _instance;
        public static ConfigManager Instance => _instance ?? (_instance = new ConfigManager());

        private readonly string _configFilePath;
        private Dictionary<string, string> _settings;

        private ConfigManager()
        {
            string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string appFolderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon");
            if (!Directory.Exists(appFolderPath)) Directory.CreateDirectory(appFolderPath);
            _configFilePath = Path.Combine(appFolderPath, "customConfigs.env");
            LoadSettings();
        }

        private void LoadSettings()
        {
            _settings = new Dictionary<string, string>();
            if (!File.Exists(_configFilePath))
            {
                CreateDefaultConfigFile();
            }

            var lines = File.ReadAllLines(_configFilePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.Trim().StartsWith("#"))
                    continue;

                var parts = line.Split(new[] { '=' }, 2);
                if (parts.Length == 2)
                {
                    _settings[parts[0].Trim()] = parts[1].Trim();
                }
            }
        }

        private void CreateDefaultConfigFile()
        {
            string defaultPasswordHash = CreateMD5("123");
            var defaultSettings = new List<string>
            {
                "# Device Settings",
                "DEVICE_IP = 192.168.1.201",
                "DEVICE_PORT = 4370",
                "",
                "# Application Settings",
                $"ADMIN_PASSWORD = {defaultPasswordHash}",
                "ENABLE_LOGGING = true",
                "SHOW_INOUT_MODE = true"
            };
            File.WriteAllLines(_configFilePath, defaultSettings);
        }

        public string GetSetting(string key)
        {
            return _settings.ContainsKey(key) ? _settings[key] : null;
        }

        public void SaveSetting(string key, string value)
        {
            if (!File.Exists(_configFilePath))
            {
                CreateDefaultConfigFile();
                LoadSettings();
            }

            var lines = File.ReadAllLines(_configFilePath).ToList();
            bool keyExists = false;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Trim().StartsWith(key + " "))
                {
                    lines[i] = $"{key} = {value}";
                    keyExists = true;
                    break;
                }
            }

            if (!keyExists)
            {
                lines.Add($"{key} = {value}");
            }

            File.WriteAllLines(_configFilePath, lines);
            _settings[key] = value;
        }

        public static string CreateMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                var sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString().ToLower();
            }
        }
    }
}

