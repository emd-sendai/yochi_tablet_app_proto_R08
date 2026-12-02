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

        string DocumentResourcesRoot { get; }
        string AramashiPdfRoot { get; }
        string AramashiPdfDire { get; }
        string OthersPdfDire { get; }
        string Others002PdfDire { get; }
        string Others003PdfDire { get; }
        string Others004PdfDire { get; }
        string Others005PdfDire { get; }
        string DocumentPdfRoot { get; }
        string LandownersPdfDire { get; }
        string WorksPdfDire { get; }

        string MediaResourcesRoot { get; }
        string MediaAramashiRoot { get; }
        string MediaMeinAramashiDire { get; }
        string MediaMeinAramashiChapterPath { get; }
        string MediaPartsAramashiDire { get; }
        string MediaPartsOthersDire { get; }

        string SlideResourcesRoot { get; }
        string AramashiSlideDire { get; }
        string OthersSlideDire { get; }
    }
}
