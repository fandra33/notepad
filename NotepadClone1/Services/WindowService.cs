using System.Windows;
using NotepadClone1.Services.Interfaces;
using NotepadClone1.Views;

namespace NotepadClone1.Services
{
    public class WindowService : IWindowService
    {
        public string? ShowInputDialog(string message, string defaultText, string title)
        {
            var dialog = new InputDialogWindow(message, defaultText)
            {
                Title = title,
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() == true)
            {
                return dialog.InputText;
            }

            return null;
        }

        public void ShowWindow(Window window)
        {
            window.Owner = Application.Current.MainWindow;
            window.Show();
        }
    }
}
