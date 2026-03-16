using System.Windows.Input;
using NotepadClone1.Commands;

namespace NotepadClone1.ViewModels
{
    public class InputDialogViewModel
    {
        public string Message { get; set; }
        public string InputText { get; set; }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        private System.Action<bool> _closeAction;

        public InputDialogViewModel(string message, string defaultText, System.Action<bool> closeAction)
        {
            Message = message;
            InputText = defaultText;
            _closeAction = closeAction;

            OkCommand = new RelayCommand(_ => _closeAction(true));
            CancelCommand = new RelayCommand(_ => _closeAction(false));
        }
    }
}
