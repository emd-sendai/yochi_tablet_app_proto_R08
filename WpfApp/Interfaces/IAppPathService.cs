namespace WpfApp.Interfaces
{
    /// <summary>
    /// アプリ内処理で使用するディレクトリ、ファイルのパスや状態を取得するためのインターフェース。
    /// </summary>
    public interface IAppPathService
    {
        string AppRoot { get; }

        string LogsDire { get; }
        string AppResourcesRoot { get; }

        string DatabaseDire { get; }
        string DatabasePath { get; }

        string DataDire {  get; }
        string SignatureDire { get; }

        string DocumentResourcesRoot { get; }
        string AramashiDocumentRoot { get; }
        string RequestsDocumentDire { get; }
        string RequestsDocumentPath { get; }
        string AramashiDocumentDire { get; }
        string GetAramashiDocumentDire(string formattedId);
        string OthersDocumentDire { get; }
        string Others002DocumentDire { get; }
        string Others003DocumentDire { get; }
        string Others004DocumentDire { get; }
        string Others005DocumentDire { get; }

        string GetOthersDocumentDire(string formattedId);

        string DocumentRoot { get; }
        string GetDocumentWorkDire(string formattedWorkId);
        string GetDocumentWorkDocDire(string formattedWorkId, string buttonFolderName);
        string GetDocumentLandownerDire(string formattedWorkId, string formattedLandownerId);
        string GetDocumentLandownerDocDire(string formattedWorkId, string formattedLandownerId, string buttonFolderName);

        string AdminDocumentRoot { get; }
        string GetAdminDocumentWorkDire(string formattedWorkId);
        string GetAdminDocumentWorkDocDire(string formattedWorkId, string buttonFolderName);
        string GetAdminDocumentLandownerDire(string formattedWorkId, string formattedLandownerId);
        string GetAdminDocumentLandownerDocDire(string formattedWorkId, string formattedLandownerId, string buttonFolderName);

        string MediaResourcesRoot { get; }
        string MediaAramashiRoot { get; }
        string MediaMeinAramashiDire { get; }
        string MediaMeinAramashiPath { get; }
        string MediaPartsDire { get; }

        string GetMediaPartsPath(int partIndex);

        string SlideResourcesRoot { get; }
        string AramashiSlideDire { get; }
        string GetAramashiSlidePath(int index);
        string OthersSlideDire { get; }
        string OthersSlide001Path { get; }
        string OthersSlide002Path { get; }
        string OthersSlide003Path { get; }
        string OthersSlide004Path { get; }

        string TempDire { get; }


        string NormalizePath(string path);

        bool CanDelete(string filePath);
    }
}
