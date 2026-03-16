namespace NotepadClone1.Models
{
    public class DocumentModel
    {
        public string FilePath { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsModified { get; set; } = false;
        public bool IsNew { get; set; } = true;
    }
}
