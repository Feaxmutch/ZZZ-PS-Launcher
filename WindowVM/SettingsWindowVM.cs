using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace ZZZ_PS_Launcher
{
    public partial class SettingsWindowVM : ObservableObject
    {
        public SettingsWindowVM()
        {
            Profiles = new(JsonSettingsService.GetAllProfiles());
            BackgroundPath = JsonSettingsService.GetBackgroundPath();

            if (JsonSettingsService.IsProfileSelected())
            {
                SelectedProfile = Profiles.FirstOrDefault(profile => profile.Name == JsonSettingsService.GetCurrentProfile().Name);
            }
        }

        [ObservableProperty] public partial ObservableCollection<Profile> Profiles { get; set; }

        [ObservableProperty] public partial Profile SelectedProfile { get; set; }

        [ObservableProperty] public partial string BackgroundPath { get; set; }

        public void OnClosed()
        {
            ApplySelection();
            JsonSettingsService.SetBackgroundPath(BackgroundPath);
            JsonSettingsService.SaveBaseSettings();
            var app = Application.Current as App;
            app.RequestUpdateBackground();
        }

        private void ApplySelection()
        {
            JsonSettingsService.SetCurrentProfile(SelectedProfile);
            JsonSettingsService.SaveBaseSettings();
        }

        [RelayCommand]
        private void AddProfile()
        {
            EditProfileWindow view = new();
            EditProfileWindowVM viewModel = new(new Profile() { Name = "Profile name (rename it now)"});
            view.DataContext = viewModel;
            viewModel.CloseAction += view.Close;
            view.ShowDialog();
            UpdateComboBox();
        }

        [RelayCommand]
        private void EditProfile()
        {
            EditProfileWindow view = new();
            EditProfileWindowVM viewModel = new(SelectedProfile);
            view.DataContext = viewModel;
            viewModel.CloseAction += view.Close;
            view.ShowDialog();
            UpdateComboBox();
        }

        [RelayCommand]
        private void DeleteProfile()
        {
            if (Profiles.Any(profile => profile.Equals(SelectedProfile)))
            {
                Profiles.Remove(SelectedProfile);
                JsonSettingsService.DeleteProfile(SelectedProfile);
                JsonSettingsService.SetCurrentProfile(new Profile());
                UpdateComboBox();
            }
        }

        [RelayCommand]
        private void BrowseBackgroundPath()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png; *.jpg; *.jpeg; *.bmp; *.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                InitialDirectory = JsonSettingsService.GetBackgroundPath()
            };

            if (dialog.ShowDialog() == true)
            {
                BackgroundPath = dialog.FileName;
                JsonSettingsService.SetBackgroundPath(BackgroundPath);
                JsonSettingsService.SaveBaseSettings();
                var app = Application.Current as App;
                app.RequestUpdateBackground();
            }
        }

        private void UpdateComboBox()
        {
            Profiles = new(JsonSettingsService.GetAllProfiles());
            if (JsonSettingsService.IsProfileSelected())
            {
                SelectedProfile = Profiles.FirstOrDefault(profile => profile.Name == JsonSettingsService.GetCurrentProfile().Name);
            }
        }
    }
}
