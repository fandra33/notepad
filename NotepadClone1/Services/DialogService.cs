using System.Windows;
using Microsoft.Win32;
using NotepadClone1.Services.Interfaces;
using NotepadClone1.ViewModels;
using NotepadClone1.Views;

namespace NotepadClone1.Services
{
    public class DialogService : IDialogService
    {
        public string? ShowOpenFileDialog(string filter, string title)
        {
            var dialog = new OpenFileDialog
            {
                Filter = filter,
                Multiselect = false,
                Title = title
            };
            
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public string? ShowSaveFileDialog(string filter, string title, string defaultFileName)
        {
            var dialog = new SaveFileDialog
            {
                Filter = filter,
                Title = title,
                FileName = defaultFileName
            };
            
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public string? ShowOpenFolderDialog(string title)
        {
            var dialog = new OpenFolderDialog
            {
                Title = title
            };
            
            return dialog.ShowDialog() == true ? dialog.FolderName : null;
        }

        public void ShowError(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public bool? ShowConfirmation(string message, string title)
        {
            var result = MessageBox.Show(message, title, MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Cancel) return null;
            return result == MessageBoxResult.Yes;
        }

        public void ShowAboutWindow()
        {
            var win = new AboutWindow();
            win.Owner = Application.Current.MainWindow;
            win.ShowDialog();
        }

        public void ShowFindReplaceWindow(MainViewModel mainViewModel, FindReplaceMode mode)
        {
            var win = new FindReplaceWindow(mainViewModel, mode);
            win.Owner = Application.Current.MainWindow;
            win.Show();
        }
    }
}
