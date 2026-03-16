using System.Windows;
using NotepadClone1.ViewModels;

namespace NotepadClone1.Views
{
    public partial class FindReplaceWindow : Window
    {
        public FindReplaceWindow(MainViewModel mainViewModel, FindReplaceMode mode)
        {
            InitializeComponent();
            var viewModel = new FindReplaceViewModel(mainViewModel, mode, Close);
            DataContext = viewModel;
            viewModel.FocusSearchBox = () => SearchBox.Focus();
            Loaded += (s, e) => viewModel.WindowLoaded(Owner);
        }
    }
}
