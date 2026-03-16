using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using NotepadClone1.Commands;
using NotepadClone1.Models;
using NotepadClone1.Services;
using NotepadClone1.Services.Interfaces;
using NotepadClone1.Views;

namespace NotepadClone1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly FileService _fileService;
        private readonly SearchService _searchService;
        private readonly IDialogService _dialogService;
        private readonly IWindowService _windowService;
        private int _newFileCounter = 0;
        private DocumentViewModel? _selectedTab;
        private bool _searchAllTabs = false;
        private bool _explorerVisible = true;
        private ObservableCollection<FileSystemItemViewModel> _fileSystemRoots;

        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
            _windowService = new WindowService();
            _fileService = new FileService();
            _searchService = new SearchService();
            _fileSystemRoots = new ObservableCollection<FileSystemItemViewModel>();
            OpenTabs = new ObservableCollection<DocumentViewModel>();

            NewFileCommand = new RelayCommand(_ => ExecuteNewFile());
            OpenFileCommand = new RelayCommand(_ => ExecuteOpenFile());
            SaveFileCommand = new RelayCommand(_ => ExecuteSaveFile(), _ => SelectedTab != null);
            SaveFileAsCommand = new RelayCommand(_ => ExecuteSaveFileAs(), _ => SelectedTab != null);
            CloseCurrentTabCommand = new RelayCommand(_ => ExecuteCloseCurrentTab(), _ => SelectedTab != null);
            CloseSpecificTabCommand = new RelayCommand(param => ExecuteCloseSpecificTab(param));
            CloseAllFilesCommand = new RelayCommand(_ => ExecuteCloseAllFiles(), _ => OpenTabs.Count > 0);
            ExitCommand = new RelayCommand(_ => Application.Current.MainWindow?.Close());
            FindCommand = new RelayCommand(_ => ExecuteFind());
            ReplaceCommand = new RelayCommand(_ => ExecuteReplace());
            ReplaceAllCommand = new RelayCommand(_ => ExecuteReplaceAll());
            ToggleSearchScopeCommand = new RelayCommand(_ => SearchAllTabs = !SearchAllTabs);
            ShowAboutCommand = new RelayCommand(_ => _dialogService.ShowAboutWindow());
            OpenFolderExplorerCommand = new RelayCommand(_ => ExecuteOpenFolderExplorer());
            ToggleExplorerVisibilityCommand = new RelayCommand(_ => ExplorerVisible = !ExplorerVisible);
            HideExplorerCommand = new RelayCommand(_ => ExplorerVisible = false);
            OpenSelectedTreeItemCommand = new RelayCommand(param => ExecuteOpenTreeItem(param));
            ClosingCommand = new RelayCommand<CancelEventArgs>(ExecuteClosing);

            ExecuteNewFile();
            LoadDefaultFileSystemRoots();
            ExplorerVisible = true;
        }

        public MainViewModel() : this(new DialogService())
        {
        }

        public ObservableCollection<DocumentViewModel> OpenTabs { get; }
        public ObservableCollection<FileSystemItemViewModel> FileSystemRoots => _fileSystemRoots;

        public DocumentViewModel? SelectedTab
        {
            get => _selectedTab;
            set
            {
                _selectedTab = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusBarText));
            }
        }

        public bool SearchAllTabs
        {
            get => _searchAllTabs;
            set
            {
                _searchAllTabs = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SearchScopeLabel));
            }
        }

        public string SearchScopeLabel => _searchAllTabs ? "All tabs" : "Selected tab";

        public bool ExplorerVisible
        {
            get => _explorerVisible;
            set { _explorerVisible = value; OnPropertyChanged(); }
        }

        public string StatusBarText
        {
            get
            {
                if (SelectedTab == null) return "Ready";
                return string.IsNullOrEmpty(SelectedTab.FilePath)
                    ? "New file — not saved"
                    : SelectedTab.FilePath;
            }
        }

        public ICommand NewFileCommand { get; }
        public ICommand OpenFileCommand { get; }
        public ICommand SaveFileCommand { get; }
        public ICommand SaveFileAsCommand { get; }
        public ICommand CloseCurrentTabCommand { get; }
        public ICommand CloseSpecificTabCommand { get; }
        public ICommand CloseAllFilesCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand FindCommand { get; }
        public ICommand ReplaceCommand { get; }
        public ICommand ReplaceAllCommand { get; }
        public ICommand ToggleSearchScopeCommand { get; }
        public ICommand ShowAboutCommand { get; }
        public ICommand OpenFolderExplorerCommand { get; }
        public ICommand ToggleExplorerVisibilityCommand { get; }
        public ICommand HideExplorerCommand { get; }
        public ICommand OpenSelectedTreeItemCommand { get; }
        public ICommand ClosingCommand { get; }

        private void ExecuteOpenTreeItem(object? param)
        {
            if (param is FileSystemItemViewModel item && !item.IsDirectory)
            {
                OpenFileByPath(item.FullPath);
            }
        }

        private void ExecuteNewFile()
        {
            _newFileCounter++;
            var model = new DocumentModel
            {
                Title = $"File {_newFileCounter}",
                IsNew = true,
                Content = string.Empty
            };
            var vm = new DocumentViewModel(model);
            vm.CloseCommand = new RelayCommand(_ => CloseTab(vm));
            OpenTabs.Add(vm);
            SelectedTab = vm;
        }

        public void OpenFileByPath(string path)
        {
            var existing = OpenTabs.FirstOrDefault(t => t.FilePath == path);
            if (existing != null)
            {
                SelectedTab = existing;
                return;
            }

            try
            {
                string content = _fileService.ReadFile(path);
                string title = Path.GetFileName(path);
                var model = new DocumentModel
                {
                    FilePath = path,
                    Title = title,
                    Content = content,
                    IsNew = false,
                    IsModified = false
                };
                var vm = new DocumentViewModel(model);
                vm.CloseCommand = new RelayCommand(_ => CloseTab(vm));
                OpenTabs.Add(vm);
                SelectedTab = vm;
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Cannot open file:\n{ex.Message}", "Error");
            }
        }

        private void ExecuteOpenFile()
        {
            var fileName = _dialogService.ShowOpenFileDialog("Text files (*.txt)|*.txt|All files (*.*)|*.*", "Open File");
            if (fileName != null)
                OpenFileByPath(fileName);
        }

        private void ExecuteSaveFile()
        {
            if (SelectedTab == null) return;
            if (SelectedTab.IsNew || string.IsNullOrEmpty(SelectedTab.FilePath))
                ExecuteSaveFileAs();
            else
                SaveTab(SelectedTab, SelectedTab.FilePath);
        }

        private void ExecuteSaveFileAs()
        {
            if (SelectedTab == null) return;
            var fileName = _dialogService.ShowSaveFileDialog("Text files (*.txt)|*.txt|All files (*.*)|*.*", "Save File As", SelectedTab.Title);
            if (fileName != null)
                SaveTab(SelectedTab, fileName);
        }

        private void SaveTab(DocumentViewModel tab, string path)
        {
            try
            {
                _fileService.WriteFile(path, tab.Content);
                tab.MarkSaved(path, Path.GetFileName(path));
                OnPropertyChanged(nameof(StatusBarText));
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Cannot save file:\n{ex.Message}", "Error");
            }
        }

        private void ExecuteClosing(CancelEventArgs e)
        {
            if (e == null) return;
            e.Cancel = !CanClose();
        }

        public bool RequestSaveIfModified(DocumentViewModel tab)
        {
            if (!tab.IsModified) return true;
            var result = _dialogService.ShowConfirmation($"'{tab.Title}' has unsaved changes. Save now?", "Unsaved Changes");

            if (result == null) return false; // Cancel
            if (result == true) // Yes
            {
                if (tab.IsNew || string.IsNullOrEmpty(tab.FilePath))
                {
                    var fileName = _dialogService.ShowSaveFileDialog("Text files (*.txt)|*.txt|All files (*.*)|*.*", "Save File As", tab.Title);
                    if (fileName != null)
                    {
                        SaveTab(tab, fileName);
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    SaveTab(tab, tab.FilePath);
                }
            }
            return true;
        }

        public bool CanClose()
        {
            var tabs = OpenTabs.ToList();
            foreach (var tab in tabs)
            {
                if (tab.IsModified)
                {
                    if (!RequestSaveIfModified(tab))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void ExecuteCloseCurrentTab()
        {
            if (SelectedTab == null) return;
            CloseTab(SelectedTab);
        }

        private void ExecuteCloseSpecificTab(object? param)
        {
            if (param is DocumentViewModel tab)
                CloseTab(tab);
        }

        public void CloseTab(DocumentViewModel tab)
        {
            if (!RequestSaveIfModified(tab)) return;
            OpenTabs.Remove(tab);
            if (OpenTabs.Count == 0)
                ExecuteNewFile();
        }

        private void ExecuteCloseAllFiles()
        {
            var tabs = OpenTabs.ToList();
            foreach (var tab in tabs)
            {
                if (!RequestSaveIfModified(tab)) return;
                OpenTabs.Remove(tab);
            }
            ExecuteNewFile();
        }

        private void ExecuteOpenFolderExplorer()
        {
            LoadDefaultFileSystemRoots();
            ExplorerVisible = true;
        }

        public void LoadFileSystemRoot(string path)
        {
            _fileSystemRoots.Clear();
            var model = new FileSystemItemModel
            {
                Name = Path.GetFileName(path).Length > 0 ? Path.GetFileName(path) : path,
                FullPath = path,
                IsDirectory = true
            };
            var vm = new FileSystemItemViewModel(model, _fileService, _windowService);
            _fileSystemRoots.Add(vm);
        }

        public void LoadDefaultFileSystemRoots()
        {
            _fileSystemRoots.Clear();
            var roots = new[] { @"C:\\", @"D:\\" };
            foreach (var path in roots)
            {
                if (!Directory.Exists(path)) continue;

                var model = new FileSystemItemModel
                {
                    Name = path,
                    FullPath = path,
                    IsDirectory = true
                };
                var vm = new FileSystemItemViewModel(model, _fileService, _windowService);
                _fileSystemRoots.Add(vm);
            }
        }

        private void ExecuteFind()
        {
            _dialogService.ShowFindReplaceWindow(this, FindReplaceMode.Find);
        }

        private void ExecuteReplace()
        {
            _dialogService.ShowFindReplaceWindow(this, FindReplaceMode.Replace);
        }

        private void ExecuteReplaceAll()
        {
            _dialogService.ShowFindReplaceWindow(this, FindReplaceMode.ReplaceAll);
        }

        private void FocusAndSelect(DocumentViewModel tab, int start, int length)
        {
            if (SelectedTab != tab)
            {
                SelectedTab = tab;
            }
            // Force redraw/focus for selection highlight to update correctly
            tab.SelectionLength = 0;
            tab.SelectionStart = start;
            tab.SelectionLength = length;
        }

        public bool FindNext(string pattern, bool caseSensitive)
        {
            if (OpenTabs.Count == 0 || string.IsNullOrEmpty(pattern) || SelectedTab == null) return false;

            var tabsToSearch = _searchAllTabs ? OpenTabs.ToList() : new System.Collections.Generic.List<DocumentViewModel> { SelectedTab };
            int startTabIndex = tabsToSearch.IndexOf(SelectedTab);
            if (startTabIndex < 0) startTabIndex = 0;

            int originalSelectionEnd = SelectedTab.SelectionStart + SelectedTab.SelectionLength;
            StringComparison comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            for (int i = 0; i < tabsToSearch.Count; i++)
            {
                int currentTabIndex = (startTabIndex + i) % tabsToSearch.Count;
                var tab = tabsToSearch[currentTabIndex];
                if (tab.Content == null) continue;

                int searchFrom = (i == 0) ? originalSelectionEnd : 0;
                
                if (searchFrom <= tab.Content.Length)
                {
                    int foundIndex = tab.Content.IndexOf(pattern, searchFrom, comparison);
                    if (foundIndex >= 0)
                    {
                        FocusAndSelect(tab, foundIndex, pattern.Length);
                        return true;
                    }
                }
            }

            // Wrap around: search the starting tab from the beginning
            var startTab = tabsToSearch[startTabIndex];
            if (startTab.Content != null)
            {
                int foundIndex = startTab.Content.IndexOf(pattern, 0, comparison);
                if (foundIndex >= 0)
                {
                    FocusAndSelect(startTab, foundIndex, pattern.Length);
                    return true;
                }
            }

            return false;
        }

        public bool FindPrevious(string pattern, bool caseSensitive)
        {
            if (OpenTabs.Count == 0 || string.IsNullOrEmpty(pattern) || SelectedTab == null) return false;

            var tabsToSearch = _searchAllTabs ? OpenTabs.ToList() : new System.Collections.Generic.List<DocumentViewModel> { SelectedTab };
            int startTabIndex = tabsToSearch.IndexOf(SelectedTab);
            if (startTabIndex < 0) startTabIndex = 0;

            int originalSelectionStart = SelectedTab.SelectionStart;
            StringComparison comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            for (int i = 0; i < tabsToSearch.Count; i++)
            {
                int currentTabIndex = (startTabIndex - i + tabsToSearch.Count) % tabsToSearch.Count;
                var tab = tabsToSearch[currentTabIndex];
                if (tab.Content == null) continue;

                int searchFrom = (i == 0) ? originalSelectionStart - 1 : tab.Content.Length - 1;

                if (searchFrom >= 0 && searchFrom < tab.Content.Length)
                {
                    int foundIndex = tab.Content.LastIndexOf(pattern, searchFrom, comparison);
                    if (foundIndex >= 0)
                    {
                        FocusAndSelect(tab, foundIndex, pattern.Length);
                        return true;
                    }
                }
            }

            // Wrap around: search the starting tab from the end
            var startTab = tabsToSearch[startTabIndex];
            if (startTab.Content != null)
            {
                int searchFrom = startTab.Content.Length - 1;
                if (searchFrom >= 0)
                {
                    int foundIndex = startTab.Content.LastIndexOf(pattern, searchFrom, comparison);
                    if (foundIndex >= 0)
                    {
                        FocusAndSelect(startTab, foundIndex, pattern.Length);
                        return true;
                    }
                }
            }

            return false;
        }

        public void ReplaceOne(string pattern, string replacement, bool caseSensitive)
        {
            if (SelectedTab == null || string.IsNullOrEmpty(pattern) || SelectedTab.Content == null) return;
            
            StringComparison comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            
            if (SelectedTab.SelectionLength == pattern.Length &&
                SelectedTab.SelectionStart + SelectedTab.SelectionLength <= SelectedTab.Content.Length &&
                string.Equals(SelectedTab.Content.Substring(SelectedTab.SelectionStart, SelectedTab.SelectionLength), pattern, comparison))
            {
                int start = SelectedTab.SelectionStart;
                SelectedTab.Content = SelectedTab.Content.Remove(start, pattern.Length).Insert(start, replacement);
                SelectedTab.SelectionStart = start + replacement.Length;
                SelectedTab.SelectionLength = 0;
                
                FindNext(pattern, caseSensitive);
            }
            else
            {
                FindNext(pattern, caseSensitive);
            }
        }

        public void ReplaceAllInScope(string pattern, string replacement, bool caseSensitive)
        {
            var targets = _searchAllTabs ? OpenTabs.ToList() : (SelectedTab != null ? new() { SelectedTab } : new());
            foreach (var tab in targets)
                tab.Content = _searchService.ReplaceAll(tab.Content, pattern, replacement, caseSensitive);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public enum FindReplaceMode { Find, Replace, ReplaceAll }
}
