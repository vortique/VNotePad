using Microsoft.Win32;
using System.IO;

namespace VNotePad
{
    public static class Dialog
    {
        /// <summary>
        /// Opens a file dialog, returns selected files.
        /// </summary>
        /// <param name="initialDir">Dialog init directory</param>
        /// <param name="title">Dialog title</param>
        /// <returns>Selected files.</returns>
        public static List<DocumentModel> ShowFileDialog(string initialDir, string? title = "Select a File")
        {
            OpenFileDialog fileDialog = new OpenFileDialog()
            {
                InitialDirectory = initialDir,
                Title = title,

                CheckFileExists = true,
                CheckPathExists = true,

                Multiselect = false
            };

            fileDialog.ShowDialog();

            List<DocumentModel> selectedDocuments = new();

            foreach (string file in fileDialog.FileNames)
            {
                try
                {
                    string content = GetFileContent(file);

                    DocumentModel document = new DocumentModel(file, Path.GetFileName(file), content);

                    selectedDocuments.Add(document);
                }
                catch { }
            }

            return selectedDocuments;
        }

        public static string ShowFolderDialog(string initialDir, string? title = "Select a Folder")
        {
            OpenFolderDialog folderDialog = new OpenFolderDialog()
            {
                InitialDirectory = initialDir,
                Title = title,

                Multiselect = false
            };

            folderDialog.ShowDialog();

            string selectedFolder = folderDialog.FolderNames[0];

            return selectedFolder;
        }

        public static string GetFileContent(string path)
        {
            using (StreamReader sr = new StreamReader(path))
            {
                return sr.ReadToEnd();
            }
        }
    }
}
