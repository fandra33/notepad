using System.Diagnostics;
using System.Windows.Input;
using NotepadClone1.Commands;

namespace NotepadClone1.ViewModels
{
    public class AboutViewModel
    {
        private readonly System.Action _closeAction;

        public AboutViewModel(System.Action closeAction)
        {
            _closeAction = closeAction;
            CloseCommand = new RelayCommand(_ => _closeAction?.Invoke());
            OpenUrlCommand = new RelayCommand(url => ExecuteOpenUrl(url as string));
        }

        public ICommand CloseCommand { get; }
        public ICommand OpenUrlCommand { get; }

        private void ExecuteOpenUrl(string? url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
        }
    }
}
