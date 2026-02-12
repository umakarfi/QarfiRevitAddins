using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitBatchFamilySaver
{
    [Transaction(TransactionMode.Manual)]
    public class BatchFamilySaverCommand : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            Autodesk.Revit.ApplicationServices.Application app = uiapp.Application;

            // 1) Ask user for folder containing .rfa files
            string folderPath = SelectFolder();
            if (string.IsNullOrEmpty(folderPath))
            {
                message = "No folder selected.";
                return Result.Cancelled;
            }

            // 2) Get all .rfa files in the folder (non-recursive by default)
            string[] rfaFiles = Directory.GetFiles(folderPath, "*.rfa", SearchOption.TopDirectoryOnly);

            if (!rfaFiles.Any())
            {
                TaskDialog.Show("Batch Family Saver", "No .rfa files found in the selected folder.");
                return Result.Succeeded;
            }

            int successCount = 0;
            int failCount = 0;

            foreach (string filePath in rfaFiles)
            {
                try
                {
                    // 3) Open the family document
                    Document familyDoc = app.OpenDocumentFile(filePath);

                    // 4) Save with same name and location
                    familyDoc.Save();

                    // 5) Close the document
                    familyDoc.Close(false); // 'false' = don't prompt to save again

                    successCount++;
                }
                catch (Exception ex)
                {
                    failCount++;
                    // Optionally log ex.Message somewhere; here we just continue
                }
            }

            TaskDialog.Show(
                "Batch Family Saver",
                $"Processed {rfaFiles.Length} files.\n" +
                $"Successfully saved: {successCount}\n" +
                $"Failed: {failCount}");

            return Result.Succeeded;
        }

        private string SelectFolder()
        {
            // Use WinForms folder browser dialog
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select folder containing Revit family (.rfa) files";
                dialog.ShowNewFolderButton = false;

                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrEmpty(dialog.SelectedPath))
                {
                    return dialog.SelectedPath;
                }
                return null;
            }
        }
    }
}
