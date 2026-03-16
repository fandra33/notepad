using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using NotepadClone1.Commands;
using System.Windows;

namespace NotepadClone1.ViewModels
{
    public class FindReplaceViewModel : INotifyPropertyChanged
    {
        private readonly MainViewModel _mainViewModel;
        private string _searchText = string.Empty;
        private string _replaceText = string.Empty;
        private bool _isCaseSensitive;
        private string _resultText = string.Empty;
        private Brush _resultColor = Brushes.LightGreen;
        private bool _isReplaceVisible = true;
        private bool _isReplaceEnabled = true;
        private bool _isFindPrevEnabled = true;
        private double _windowHeight = 240;
        private System.Action? _closeAction;
        private double _top;
        private double _left;
        public System.Action? FocusSearchBox { get; set; }
        private double _windowWidth = 400; // A default value

        public FindReplaceViewModel(MainViewModel mainViewModel, FindReplaceMode mode, System.Action closeAction)
        {
            _mainViewModel = mainViewModel;
            _closeAction = closeAction;

            FindNextCommand = new RelayCommand(_ => ExecuteFindNext(), _ => !string.IsNullOrEmpty(SearchText));
            FindPrevCommand = new RelayCommand(_ => ExecuteFindPrev(), _ => !string.IsNullOrEmpty(SearchText) && IsFindPrevEnabled);
            ReplaceCommand = new RelayCommand(_ => ExecuteReplace(), _ => !string.IsNullOrEmpty(SearchText) && IsReplaceEnabled);
            ReplaceAllCommand = new RelayCommand(_ => ExecuteReplaceAll(), _ => !string.IsNullOrEmpty(SearchText) && IsReplaceEnabled);
            CloseCommand = new RelayCommand(_ => _closeAction?.Invoke());

            if (mode == FindReplaceMode.Find)
            {
                IsReplaceEnabled = false;
                IsReplaceVisible = false;
                WindowHeight = 200;
            }
            else if (mode == FindReplaceMode.ReplaceAll)
            {
                IsFindPrevEnabled = false;
                // Typically FindNext could also be disabled, but let's just keep finding available unless restricted.
            }
        }

        public void WindowLoaded(Window owner)
        {
            if (owner != null)
            {
                Top = owner.Top + 60;
                Left = owner.Left + owner.Width - WindowWidth - 50;
            }
            FocusSearchBox?.Invoke();
        }

        public double Top
        {
            get => _top;
            set { _top = value; OnPropertyChanged(); }
        }

        public double Left
        {
            get => _left;
            set { _left = value; OnPropertyChanged(); }
        }

        public double WindowWidth
        {
            get => _windowWidth;
            set { _windowWidth = value; OnPropertyChanged(); }
        }

        public double WindowHeight
        {
            get => _windowHeight;
            set { _windowHeight = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public string ReplaceText
        {
            get => _replaceText;
            set { _replaceText = value; OnPropertyChanged(); }
        }

        public bool IsCaseSensitive
        {
            get => _isCaseSensitive;
            set { _isCaseSensitive = value; OnPropertyChanged(); }
        }

        public string ScopeLabel => _mainViewModel.SearchScopeLabel;

        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        public Brush ResultColor
        {
            get => _resultColor;
            set { _resultColor = value; OnPropertyChanged(); }
        }

        public bool IsReplaceVisible
        {
            get => _isReplaceVisible;
            set { _isReplaceVisible = value; OnPropertyChanged(); }
        }

        public bool IsReplaceEnabled
        {
            get => _isReplaceEnabled;
            set { _isReplaceEnabled = value; OnPropertyChanged(); }
        }

        public bool IsFindPrevEnabled
        {
            get => _isFindPrevEnabled;
            set { _isFindPrevEnabled = value; OnPropertyChanged(); }
        }

        public ICommand FindNextCommand { get; }
        public ICommand FindPrevCommand { get; }
        public ICommand ReplaceCommand { get; }
        public ICommand ReplaceAllCommand { get; }
        public ICommand CloseCommand { get; }

        private void ExecuteFindNext()
        {
            if (_mainViewModel.FindNext(SearchText, IsCaseSensitive))
                SetResult("Match found.", Brushes.LightGreen);
            else
                SetResult("No matches found.", Brushes.OrangeRed);
        }

        private void ExecuteFindPrev()
        {
            if (_mainViewModel.FindPrevious(SearchText, IsCaseSensitive))
                SetResult("Match found.", Brushes.LightGreen);
            else
                SetResult("No matches found.", Brushes.OrangeRed);
        }

        private void ExecuteReplace()
        {
            _mainViewModel.ReplaceOne(SearchText, ReplaceText, IsCaseSensitive);
            SetResult("Replaced / Looked for next.", Brushes.LightGreen);
        }

        private void ExecuteReplaceAll()
        {
            _mainViewModel.ReplaceAllInScope(SearchText, ReplaceText, IsCaseSensitive);
            SetResult($"Replaced all occurrences in {_mainViewModel.SearchScopeLabel}.", Brushes.LightGreen);
        }

        private void SetResult(string text, Brush color)
        {
            ResultText = text;
            ResultColor = color;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            // Trigger command re-evaluation when typing
            if (name == nameof(SearchText))
                CommandManager.InvalidateRequerySuggested();
        }
    }
}
