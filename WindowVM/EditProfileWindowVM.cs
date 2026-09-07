using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibGit2Sharp;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;

namespace ZZZ_PS_Launcher
{
    public class ToolPathItem 
    {
        private string _path = string.Empty;

        public string Path
        {
            get => _path;
            set
            {
                if (_path != value)
                {
                    _path = value;
                    OnPropertyChanged(nameof(Path));
                }
            }
        }

        public ToolPathItem(string path = "")
        {
            _path = path;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public partial class EditProfileWindowVM : ObservableObject
    {
        private Profile _profile;
        private GitController _gitController;

        public EditProfileWindowVM()
        {
        }

        public EditProfileWindowVM(Profile profile)
        {
            _profile = profile;
            _gitController = new(_profile.Patches.ServerPatch);
            var toolsItems = _profile.Patches.ToolsPath.Select(path => new ToolPathItem(path));
            Tools = new ObservableCollection<ToolPathItem>(toolsItems);
            UpdateComboBox();
            Initialize();
        }

        public event Action? CloseAction;

        [ObservableProperty] public partial string Name { get; set; }
        
        [ObservableProperty] public partial string ZigArgument { get; set; }

        [ObservableProperty] public partial Branch SelectedBranch { get; set; }

        [ObservableProperty] public partial string ServerPath { get; set; }

        [ObservableProperty] public partial string ClientPath { get; set; }

        [ObservableProperty] public partial ObservableCollection<ToolPathItem> Tools { get; set; }

        [ObservableProperty] public partial ObservableCollection<Branch> Branches { get; set; }

        private void UpdateComboBox()
        {
            var branchesList = _gitController.GetAllBranches();
            Branches = new ObservableCollection<Branch>(branchesList);
            var currentBranch = _gitController.GetCurrentBranch();
            SelectedBranch = Branches.FirstOrDefault(b => b.CanonicalName == currentBranch.CanonicalName);
        }

        private void Initialize()
        {
            Name = _profile.Name;
            ZigArgument = _profile.ZigArgument;
            ServerPath = _profile.Patches?.ServerPatch ?? string.Empty;
            ClientPath = _profile.Patches?.ClientPatch ?? string.Empty;
            var toolsItems = _profile.Patches?.ToolsPath.Select(path => new ToolPathItem(path)) ?? Array.Empty<ToolPathItem>();
            Tools = new ObservableCollection<ToolPathItem>(toolsItems);

            if (ClientPath != string.Empty && _profile.ServerBranch != string.Empty)
            {
                _gitController = new(ServerPath);
                Task.Run(() => _gitController.SetBranch(_profile.ServerBranch)).GetAwaiter().GetResult();
            }

            UpdateComboBox();
        }

        private void UpdateProfile()
        {
            _profile.Name = Name;
            _profile.ZigArgument = ZigArgument;
            _profile.Patches.ServerPatch = ServerPath;
            _profile.Patches.ClientPatch = ClientPath;
            _profile.Patches.ToolsPath = Tools.Select(item => item.Path).ToList();
            _profile.ServerBranch = SelectedBranch.FriendlyName;
        }

        partial void OnServerPathChanged(string value)
        {
            _gitController = new(value);
            UpdateComboBox();
        }

        [RelayCommand]
        private void SaveProfile()
        {
            UpdateProfile();
            _gitController = new(_profile.Patches.ServerPatch);

            if (_gitController.IsRepoExist() == false)
            {
                MessageBox.Show("Путь к серверу не распознан как репозиторий");
                return;
            }

            if (File.Exists(ClientPath) == false)
            {
                MessageBox.Show($"файла по пути {ClientPath} не существует");
                return;
            }

            foreach (var tool in Tools)
            {
                if (File.Exists(tool.Path) == false)
                {
                    MessageBox.Show($"файла по пути {tool.Path} не существует");
                    return;
                }
            }

            JsonSettingsService.SaveProfile(_profile);
            CloseAction?.Invoke();
        }

        [RelayCommand]
        private void AddTool()
        {
            Tools.Add(new ToolPathItem());
        }

        [RelayCommand]
        private void RemoveTool(ToolPathItem item)
        {
            if (item != null)
            {
                Tools.Remove(item);
            }
        }

        [RelayCommand]
        private void BrowseToolPath(ToolPathItem item)
        {
            if (item == null) return;
            var dialog = new OpenFileDialog
            {
                Filter = "Все файлы (*.*)|*.*|Исполняемые файлы (*.exe)|*.exe"
            };

            if (dialog.ShowDialog() == true)
            {
                item.Path = dialog.FileName;
            }
        }

        [RelayCommand]
        private void BrowseServerPath()
        {
            var dialog = new OpenFolderDialog();
            
            if (dialog.ShowDialog() == true)
            {
                ServerPath = dialog.FolderName;
            }
        }

        [RelayCommand]
        private void BrowseClientPath()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Все файлы (*.*)|*.*|Исполняемые файлы (*.exe)|*.exe"
            };

            if (dialog.ShowDialog() == true)
            {
                ClientPath = dialog.FileName;
            }
        }
    }
}
