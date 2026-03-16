using System.Windows;
using NotepadClone1.ViewModels;
using NotepadClone1.Services;

namespace NotepadClone1
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel(new DialogService());
            DataContext = _viewModel;
        }
    }
}