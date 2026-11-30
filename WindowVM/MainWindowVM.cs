using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibGit2Sharp;
using System.IO;
using System.Windows;

namespace ZZZ_PS_Launcher
{
    public partial class MainWindowVM : ObservableObject
    {
        private GitController? _gitController;
        private ProcessController _serverProcess;
        private ProcessStarter _clientStarter;
        private List<ProcessController> _toolProcesses;
        private Window _view;

        public MainWindowVM()
        {
            _clientStarter = new();
            _toolProcesses = new();
            BackgroundPath = JsonSettingsService.GetBackgroundPath();
            var app = Application.Current as App;
            app.OnUpdateBackground += () => BackgroundPath = JsonSettingsService.GetBackgroundPath();
        }

        private string ServerExec => "zig";

        [ObservableProperty] public partial string LaunchStatus { get; set; } = string.Empty;

        [ObservableProperty] public partial string BackgroundPath { get; set; } = string.Empty;

        [ObservableProperty] public partial bool IsUseGit { get; set; } = true;

        public void SetView(Window view)
        {
            if (_view != null) return;
            _view = view;
        }

        public void OnClosed()
        {
            KillAll();
        }

        private void KillAll()
        {
            if (_serverProcess != null)
            {
                _serverProcess.Kill();
            }

            foreach (var toolProcess in _toolProcesses)
            {
                toolProcess.Kill();
            }
        }

        [RelayCommand]
        private void OpenSettings()
        {
            SettingsWindow view = new();
            view.DataContext = new SettingsWindowVM();
            view.Owner = _view;
            view.Show();
        }

        private bool CanLaunch()
        {
            return LaunchStatus == string.Empty;
        }

        [RelayCommand(CanExecute = nameof(CanLaunch))]
        private async Task StartLaunching()
        {
            try
            {
                await Task.Run(async () => await LaunchTask());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошло исключение: {ex.Message}");
            }

            UpdateStatus(string.Empty);
        }

        private async Task LaunchTask()
        {
            if (JsonSettingsService.IsProfileSelected() == false)
            {
                MessageBox.Show("Профиль не выбран. Пожалуйста выберите профиль");
                return;
            }

            Profile currentProfile = JsonSettingsService.GetCurrentProfile();
            string clientPath = currentProfile.Patches.ClientPatch;
            string serverPath = currentProfile.Patches.ServerPatch;
            _gitController = new(serverPath);

            if (_serverProcess != null)
            {
                _serverProcess.Kill();
            }

            _serverProcess = new(ServerExec, serverPath, currentProfile.ZigArgument);
            await RunServer(serverPath);

            foreach (var toolProcess in _toolProcesses)
            {
                toolProcess.Kill();
            }

            _toolProcesses.Clear();

            for (int i = 0; i < currentProfile.Patches.ToolsPath.Count; i++)
            {
                string fileName = currentProfile.Patches.ToolsPath[i];
                string directory = Path.GetDirectoryName(fileName) ?? string.Empty;
                _toolProcesses.Add(new ProcessController(fileName, directory, ""));
                string name = Path.GetFileName(fileName);
                UpdateStatus($"Запуск {name}");
                await _toolProcesses[i].Start(false);
            }

            UpdateStatus($"Запуск клиента");
            await _clientStarter.StartProcess(clientPath, Path.GetDirectoryName(clientPath), "");
        }

        private void UpdateStatus(string content)
        {
            LaunchStatus = content;
        }

        private async Task RunServer(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath)) return;
            Profile profile = JsonSettingsService.GetCurrentProfile();
            
            if (IsUseGit)
            {
                _gitController = new(profile.Patches.ServerPatch);
                UpdateStatus("Обновление репозитория");
                await _gitController.Fetch();
                await _gitController.Pull();

                Branch branchOnServer = _gitController.GetCurrentBranch();
                string branchOnProfile = profile.ServerBranch;

                if (branchOnProfile != branchOnServer.FriendlyName)
                {
                    UpdateStatus("Смена ветки");
                    await _gitController.SetBranch(branchOnProfile);
                }
            }

            UpdateStatus("Запуск сервера");
            await _serverProcess.Start();
        }
    }
}
