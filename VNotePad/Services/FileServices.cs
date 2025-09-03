using System.IO;
using System.Windows;

namespace VNotePad
{
    public static class FileServices
    {
        public static DocumentModel QuietCreateFile(string name, string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Directory doesn't exists.");

                return null;
            }

            string fullPath = Path.Join(path, name);

            if (File.Exists(Path.Join(path, name)))
            {
                Console.WriteLine("File already exists.");

                return null;
            }

            try
            {
                DocumentModel newFileDocumentModel = new(fullPath, name, "");

                File.Create(fullPath);

                return newFileDocumentModel;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("No permission to create file.");

                return null;
            }
        }

        public static DocumentModel CreateFile(string name, string path)
        {
            if (!Directory.Exists(path))
            {
                MessageBox.Show("Path doesn't exists!", "Error!");

                return null;
            }

            string fullPath = Path.Join(path, name);

            if (File.Exists(Path.Join(path, name)))
            {
                MessageBox.Show("File with same name already exists!");

                return null;
            }

            try
            {
                DocumentModel newFileDocumentModel = new(fullPath, name, "");

                File.Create(fullPath);

                return newFileDocumentModel;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Unauthorized Access!", "Error!");

                return null;
            }
        }
    }
}
