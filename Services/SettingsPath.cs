using System.IO;

namespace ZZZ_PS_Launcher
{
    public static class SettingsPath
    {
        public static readonly string AppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        public static string BaseFolder { get; } = Path.Combine(AppData, "ZZZ_PS_Launcher");
        public static string BaseSettings { get; } = Path.Combine(BaseFolder, "Settings.json");
        public static string ProfilesFolder { get; } = Path.Combine(BaseFolder, "Profiles");

        public static void EnsureDirectoriesExist()
        {
            Directory.CreateDirectory(BaseFolder);
            Directory.CreateDirectory(ProfilesFolder);
        }

        public static string GetProfilePath(string profileName)
        {
            string safeName = string.Join("_", profileName.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(ProfilesFolder, $"{safeName}.json");
        }
    }
}
