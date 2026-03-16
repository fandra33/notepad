using System.Windows;

namespace NotepadClone1.Services.Interfaces
{
    public interface IWindowService
    {
        string? ShowInputDialog(string message, string defaultText, string title);
        void ShowWindow(Window window);
    }
}
