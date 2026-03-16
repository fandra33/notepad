using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using NotepadClone1.Commands;
using NotepadClone1.Models;
using NotepadClone1.Services;
using NotepadClone1.Services.Interfaces;

namespace NotepadClone1.ViewModels
{
    public class FileSystemItemViewModel : INotifyPropertyChanged
    {
        private readonly FileSystemItemModel _model;
        private readonly FileService _fileService;
        private readonly IWindowService? _windowService;
        private bool _isExpanded;
        private bool _isSelected;
        private bool _childrenLoaded = false;
        private ObservableCollection<FileSystemItemViewModel> _children;
        private static string? s_copiedFolderPath;

        private static readonly FileSystemItemViewModel DummyChild = new();

        private FileSystemItemViewModel()
        {
            _model = new FileSystemItemModel();
            _fileService = new FileService();
            _children = new ObservableCollection<FileSystemItemViewModel>();
            CopyPathCommand = new RelayCommand(_ => { });
            NewFileCommand = new RelayCommand(_ => { });
            CopyFolderCommand = new RelayCommand(_ => { });
            PasteFolderCommand = new RelayCommand(_ => { }, _ => false);
        }

        public FileSystemItemViewModel(FileSystemItemModel model, FileService fileService, IWindowService? windowService)
        {
            _model = model;
            _fileService = fileService;
            _windowService = windowService;
            _children = new ObservableCollection<FileSystemItemViewModel>();

            if (model.IsDirectory)
                _children.Add(DummyChild);

            CopyPathCommand = new RelayCommand(_ => ExecuteCopyPath());
            NewFileCommand = new RelayCommand(_ => ExecuteNewFile(), _ => IsDirectory);
            CopyFolderCommand = new RelayCommand(_ => ExecuteCopyFolder(), _ => IsDirectory);
            PasteFolderCommand = new RelayCommand(_ => ExecutePasteFolder(), _ => IsDirectory && !string.IsNullOrEmpty(s_copiedFolderPath) && Directory.Exists(s_copiedFolderPath));
        }
        public string Name => _model.Name;
        public string FullPath => _model.FullPath;
        public bool IsDirectory => _model.IsDirectory;

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value) return;
                _isExpanded = value;
                if (_isExpanded && !_childrenLoaded)
                    LoadChildren();
                OnPropertyChanged();
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public ObservableCollection<FileSystemItemViewModel> Children => _children;

        public ICommand CopyPathCommand { get; }
        public ICommand NewFileCommand { get; }
        public ICommand CopyFolderCommand { get; }
        public ICommand PasteFolderCommand { get; }

        public void LoadChildren()
        {
            _childrenLoaded = true;
            _children.Clear();

            try
            {
                foreach (var dir in Directory.GetDirectories(_model.FullPath))
                {
                    var model = new FileSystemItemModel
                    {
                        Name = Path.GetFileName(dir),
                        FullPath = dir,
                        IsDirectory = true
                    };
                    _children.Add(new FileSystemItemViewModel(model, _fileService, _windowService));
                }

                foreach (var file in Directory.GetFiles(_model.FullPath))
                {
                    var model = new FileSystemItemModel
                    {
                        Name = Path.GetFileName(file),
                        FullPath = file,
                        IsDirectory = false
                    };
                    _children.Add(new FileSystemItemViewModel(model, _fileService, _windowService));
                }
            }
            catch { }
        }

        private async void ExecuteCopyPath()
        {
            // Clipboard operations can fail if another process has it open.
            // Retry a few times with a small delay without blocking the UI thread.
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    Clipboard.SetText(_model.FullPath);
                    return;
                }
                catch (System.Runtime.InteropServices.COMException)
                {
                    await Task.Delay(50);
                }
            }
        }

        private void ExecuteNewFile()
        {
            if (!IsDirectory || _windowService == null) return;
            try
            {
                var inputText = _windowService.ShowInputDialog("Enter new file name (with extension):", "New file.txt", "New File");
                
                if (!string.IsNullOrWhiteSpace(inputText))
                {
                    string newPath = Path.Combine(FullPath, inputText.Trim());
                    
                    if (!File.Exists(newPath))
                    {
                        File.WriteAllText(newPath, "");
                        IsExpanded = true;
                        if (_childrenLoaded) LoadChildren();
                    }
                    else
                    {
                        MessageBox.Show("A file with this name already exists.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch { }
        }

        private void ExecuteCopyFolder()
        {
            if (!IsDirectory || !Directory.Exists(FullPath)) return;
            s_copiedFolderPath = FullPath;
            CommandManager.InvalidateRequerySuggested();
        }

        private void ExecutePasteFolder()
        {
            if (!IsDirectory || string.IsNullOrEmpty(s_copiedFolderPath) || !Directory.Exists(s_copiedFolderPath)) return;
            try
            {
                string folderName = Path.GetFileName(s_copiedFolderPath);
                if (string.IsNullOrEmpty(folderName)) folderName = "CopiedFolder";
                
                string destPath = Path.Combine(FullPath, folderName);
                int counter = 1;
                string originalDest = destPath;
                while (Directory.Exists(destPath))
                {
                    destPath = $"{originalDest} ({counter})";
                    counter++;
                }

                CopyDirectory(s_copiedFolderPath, destPath);

                IsExpanded = true;
                if (_childrenLoaded) LoadChildren();
            }
            catch { }
        }

        private void CopyDirectory(string sourceDir, string destinationDir)
        {
            Directory.CreateDirectory(destinationDir);
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                File.Copy(file, Path.Combine(destinationDir, Path.GetFileName(file)));
            }
            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                CopyDirectory(dir, Path.Combine(destinationDir, Path.GetFileName(dir)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
