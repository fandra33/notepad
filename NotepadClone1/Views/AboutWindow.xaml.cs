using System.Windows;
using NotepadClone1.ViewModels;

namespace NotepadClone1.Views
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
            DataContext = new AboutViewModel(Close);
        }
    }
}
