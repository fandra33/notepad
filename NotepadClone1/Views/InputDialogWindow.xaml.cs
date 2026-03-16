using System.Windows;
using NotepadClone1.ViewModels;

namespace NotepadClone1.Views
{
    public partial class InputDialogWindow : Window
    {
        public string InputText => (DataContext as InputDialogViewModel)?.InputText ?? "";

        public InputDialogWindow(string message, string defaultText = "")
        {
            InitializeComponent();
            DataContext = new InputDialogViewModel(message, defaultText, (result) => DialogResult = result);
            InputTextBox.SelectAll();
            InputTextBox.Focus();
        }
    }
}