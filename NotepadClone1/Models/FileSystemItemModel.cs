namespace NotepadClone1.Models
{
    public class FileSystemItemModel
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public bool IsDirectory { get; set; }
    }
}
