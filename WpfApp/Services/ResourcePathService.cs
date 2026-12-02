using System.IO;
using WpfApp.Interfaces;

namespace WpfApp.Services
{
    /// <summary>
    /// 初期ファイルのディレクトリ、ファイルのパスを取得するサービスクラス。
    /// </summary>
    public class ResourcePathService : IResourcePathService
    {
        /// <summary>
        /// ProgramFiles内の実行フォルダ（インストーラで作成）
        /// </summary>
        public string Root => AppDomain.CurrentDomain.BaseDirectory;

        public string DataDire => Path.Combine(Root, "Data");

        public string DatabaseDire => Path.Combine(Root, "Database");
        public string DatabasePath => Path.Combine(DatabaseDire, "YouchiNego.db");

        public string InitialDataDire => Path.Combine(Root, "InitialData");
        public string ButtonsInitialDataPath => Path.Combine(InitialDataDire, "Buttons.json");
        public string WorksInitialDataPath => Path.Combine(InitialDataDire, "Works.json");
        public string LandownersInitialDataPath => Path.Combine(InitialDataDire, "Landowners.json");
        public string WorkLandownersInitialDataPath => Path.Combine(InitialDataDire, "WorkLandowners.json");


        public string DocumentResourcesRoot => Path.Combine(Root, "DocumentResources");

        public string AramashiPdfRoot => Path.Combine(DocumentResourcesRoot, "Aramashi");

        public string AramashiPdfDire => Path.Combine(AramashiPdfRoot, "Aramashi");

        public string OthersPdfDire => Path.Combine(AramashiPdfRoot, "Others");

        public string Others002PdfDire => Path.Combine(OthersPdfDire, "002");

        public string Others003PdfDire => Path.Combine(OthersPdfDire, "003");

        public string Others004PdfDire => Path.Combine(OthersPdfDire, "004");

        public string Others005PdfDire => Path.Combine(OthersPdfDire, "005");

        public string DocumentPdfRoot => Path.Combine(DocumentResourcesRoot, "Documents");

        public string LandownersPdfDire => Path.Combine(DocumentPdfRoot, "Landowners");

        public string WorksPdfDire => Path.Combine(DocumentPdfRoot, "Works");


        public string MediaResourcesRoot => Path.Combine(Root, "MediaResources");

        public string MediaAramashiRoot => Path.Combine(MediaResourcesRoot, "Aramashi");

        public string MediaMeinAramashiDire => Path.Combine(MediaAramashiRoot, "Main");

        public string MediaMeinAramashiChapterPath => Path.Combine(MediaMeinAramashiDire, "chapters.json");

        public string MediaPartsAramashiDire => Path.Combine(MediaAramashiRoot, "Parts", "Aramashi");

        public string MediaPartsOthersDire => Path.Combine(MediaAramashiRoot, "Parts", "Others");


        public string SlideResourcesRoot => Path.Combine(Root, "SlideResources");

        public string AramashiSlideDire => Path.Combine(SlideResourcesRoot, "Aramashi");

        public string OthersSlideDire => Path.Combine(SlideResourcesRoot, "Others");
    }
}
