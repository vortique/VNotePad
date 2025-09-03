using PropertyChanged;
using System.IO;

namespace VNotePad
{
    [AddINotifyPropertyChangedInterface]
    public class FileActionsViewModel
    {
        #region Public Properties

        public DocumentModel Document { get; set; } = new DocumentModel(null, null, null);

        public RelayCommand OpenFileCommand { get; }

        public RelayCommand NewFileCommand { get; }

        #endregion

        #region Constructor

        public FileActionsViewModel(string name, string path, string content)
        {
            Document.Name = name;
            Document.FilePath = path;
            Document.Content = content;

            OpenFileCommand = new RelayCommand(OpenFileAction, _ => true);
        }

        #endregion

        #region Open File

        public void OpenFileAction(object? obj)
        {
            List<DocumentModel> selectedDocuments = Dialog.ShowFileDialog(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Select a File to Open");

            if (selectedDocuments.Count == 0)
            {
                return;
            }
            else if (selectedDocuments.Count == 1)
            {
                Document = selectedDocuments[0];
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        #endregion

        #region New File

        public void NewFileAction(object? obj)
        {
            
        }

        #endregion

        #region Save File

        public void SaveFileAction(object? obj)
        {

        }

        #endregion
    }
}
