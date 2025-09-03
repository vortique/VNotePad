namespace VNotePad
{
    public class DocumentModel
    {
        public string Name { get; set; }

        public string Content { get; set; }

        public string FilePath { get; set; }

        public DocumentModel(string filePath, string name, string content)
        {
            Name = name;
            Content = content;
            FilePath = filePath;
        }
    }
}
