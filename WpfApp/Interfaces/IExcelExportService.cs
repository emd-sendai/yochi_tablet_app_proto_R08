using WpfApp.Screens.Admin.Models;

namespace WpfApp.Interfaces
{
    public interface IExcelExportService
    {
        void ExportDocumentList(string path, Dictionary<int, List<FileItemData>> fileItemsDictionary);
    }
}
