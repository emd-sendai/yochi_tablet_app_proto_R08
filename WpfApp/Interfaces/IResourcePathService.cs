namespace WpfApp.Interfaces
{
    /// <summary>
    /// 初期ファイルのディレクトリ、ファイルのパスを取得するためのインターフェース。
    /// </summary>
    public interface IResourcePathService
    {
        string Root { get; }

        string DataDire { get; }

        string DatabaseDire { get; }
        string DatabasePath { get; }

        string InitialDataDire { get; }
        string ButtonsInitialDataPath { get; }
        string WorksInitialDataPath { get; }
        string LandownersInitialDataPath { get; }
        string WorkLandownersInitialDataPath { get; }
        string VideoChaptersInitialDataPath { get; }

        string DocumentResourcesRoot { get; }
        string AramashiDocumentRoot { get; }
        string RequestsDocumentDire { get; }
        string RequestsDocumentPath { get; }
        string AramashiDocumentDire { get; }
        string OthersDocumentDire { get; }
        string Others003DocumentDire { get; }
        string Others004DocumentDire { get; }

        string MediaResourcesRoot { get; }

        string SlideResourcesRoot { get; }
        string AramashiSlideDire { get; }
        string OthersSlideDire { get; }
    }
}
