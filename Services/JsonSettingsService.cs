using System.Text.Json;
using System.IO;

namespace ZZZ_PS_Launcher
{
    public static class JsonSettingsService
    {
        private static readonly string _defaultBackgroundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Default backgrounds", "Equalizing_Test.png");

        private static JsonSerializerOptions _serializationOptions = new()
        {
            WriteIndented = true
        };
        private static BaseSettings _baseSettings;

        static JsonSettingsService()
        {
            SettingsPath.EnsureDirectoriesExist();

            if (File.Exists(SettingsPath.BaseSettings))
            {
                string jsonBaseSettings = File.ReadAllText(SettingsPath.BaseSettings);
                _baseSettings = JsonSerializer.Deserialize<BaseSettings>(jsonBaseSettings);
            }

            if (_baseSettings == null)
            {
                _baseSettings = new()
                {
                    CurrentProfileName = string.Empty,
                    BackgroundPath = _defaultBackgroundPath
                };

                SaveBaseSettings();
            }
        }

        public static void SaveBaseSettings()
        {
            string jsonBaseSettings = JsonSerializer.Serialize(_baseSettings, _serializationOptions);
            File.WriteAllText(SettingsPath.BaseSettings, jsonBaseSettings);
        }

        public static string GetBackgroundPath()
        {
            return _baseSettings.BackgroundPath;
        }

        public static void SetBackgroundPath(string pathValue)
        {
            _baseSettings.BackgroundPath = pathValue;
        }

        public static void SaveProfile(Profile profile)
        {
            string jsonProfile = JsonSerializer.Serialize(profile, _serializationOptions);
            string profilePath = SettingsPath.GetProfilePath(profile.Name);
            File.WriteAllText(profilePath, jsonProfile);
        }

        public static void DeleteProfile(Profile profile)
        {
            string profilePath = SettingsPath.GetProfilePath(profile.Name);

            if (File.Exists(profilePath))
            {
                File.Delete(profilePath);
            }
        }

        public static bool IsProfileSelected()
        {
            return _baseSettings.CurrentProfileName != string.Empty;
        }

        public static Profile GetCurrentProfile()
        {
            if (IsProfileSelected() == false)
            {
                throw new InvalidOperationException("Профиль не был выбран");
            }

            if (File.Exists(SettingsPath.GetProfilePath(_baseSettings.CurrentProfileName)) == false)
            {
                throw new FileNotFoundException("Файла текущего профиля не существует");
            }

            string jsonProfile = File.ReadAllText(SettingsPath.GetProfilePath(_baseSettings.CurrentProfileName));
            return JsonSerializer.Deserialize<Profile>(jsonProfile);
        }

        public static Profile[] GetAllProfiles()
        {
            string[] allFiles = Directory.GetFiles(SettingsPath.ProfilesFolder);
            string[] jsonFIles = allFiles.Where(filePath => filePath.EndsWith(".json")).ToArray();
            List<Profile> profiles = new();

            foreach (var filePath in jsonFIles)
            {
                string jsonProfile = File.ReadAllText(filePath);
                profiles.Add(JsonSerializer.Deserialize<Profile>(jsonProfile));
            }

            return profiles.ToArray();
        }

        public static void SetCurrentProfile(Profile profile)
        {
            _baseSettings.CurrentProfileName = profile.Name;
        }
    }
}
