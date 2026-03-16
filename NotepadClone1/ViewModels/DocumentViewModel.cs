using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using NotepadClone1.Commands;
using NotepadClone1.Models;

namespace NotepadClone1.ViewModels
{
    public class DocumentViewModel : INotifyPropertyChanged
    {
        private readonly DocumentModel _model;
        private string _content;
        private int _caretIndex;
        private int _selectionStart;
        private int _selectionLength;
        private ICommand? _closeCommand;

        public DocumentViewModel(DocumentModel model)
        {
            _model = model;
            _content = model.Content;
        }

        public DocumentModel Model => _model;

        public string FilePath
        {
            get => _model.FilePath;
            set
            {
                _model.FilePath = value;
                OnPropertyChanged();
            }
        }

        public bool IsNew
        {
            get => _model.IsNew;
            set
            {
                _model.IsNew = value;
                OnPropertyChanged();
            }
        }

        public bool IsModified
        {
            get => _model.IsModified;
            private set
            {
                _model.IsModified = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayTitle));
            }
        }

        public string Title
        {
            get => _model.Title;
            set
            {
                _model.Title = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayTitle));
            }
        }

        public string DisplayTitle => IsModified ? $"● {_model.Title}" : _model.Title;

        public ICommand? CloseCommand
        {
            get => _closeCommand;
            set
            {
                _closeCommand = value;
                OnPropertyChanged();
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                if (_content == value) return;
                _content = value;
                _model.Content = value;
                IsModified = true;
                OnPropertyChanged();
            }
        }

        public int CaretIndex
        {
            get => _caretIndex;
            set { _caretIndex = value; OnPropertyChanged(); }
        }

        public int SelectionStart
        {
            get => _selectionStart;
            set { _selectionStart = value; OnPropertyChanged(); }
        }

        public int SelectionLength
        {
            get => _selectionLength;
            set { _selectionLength = value; OnPropertyChanged(); }
        }

        public void MarkSaved(string filePath, string title)
        {
            _model.FilePath = filePath;
            _model.Title = title;
            _model.IsNew = false;
            _model.IsModified = false;
            IsModified = false;
            OnPropertyChanged(nameof(FilePath));
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(IsNew));
        }

        public void MarkClean()
        {
            _model.IsModified = false;
            IsModified = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
