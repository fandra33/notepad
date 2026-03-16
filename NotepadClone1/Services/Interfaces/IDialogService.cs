using NotepadClone1.ViewModels;

namespace NotepadClone1.Services.Interfaces
{
    public interface IDialogService
    {
        string? ShowOpenFileDialog(string filter, string title);
        string? ShowSaveFileDialog(string filter, string title, string defaultFileName);
        string? ShowOpenFolderDialog(string title);
        void ShowError(string message, string title);
        bool? ShowConfirmation(string message, string title); // True = Yes, False = No, Null = Cancel
        void ShowAboutWindow();
        void ShowFindReplaceWindow(MainViewModel mainViewModel, FindReplaceMode mode);
    }
}
