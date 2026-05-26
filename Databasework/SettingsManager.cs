using System;
using System.IO;
using Newtonsoft.Json;
using NLog;

namespace Databasework
{
    public static class SettingsManager
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private static readonly string SettingsFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "appsettings.json"
        );

        public static AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    var settings = JsonConvert.DeserializeObject<AppSettings>(json);
                    logger.Info("Settings loaded successfully");
                    return settings ?? new AppSettings();
                }
                else
                {
                    logger.Info("Settings file not found, using defaults");
                    return new AppSettings();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to load settings, using defaults");
                return new AppSettings();
            }
        }

        public static bool SaveSettings(AppSettings settings)
        {
            try
            {
                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(SettingsFilePath, json);
                logger.Info("Settings saved successfully");
                return true;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to save settings");
                return false;
            }
        }

        public static void ResetToDefaults()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    File.Delete(SettingsFilePath);
                    logger.Info("Settings reset to defaults");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to reset settings");
            }
        }
    }
}