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
        public string VideoChaptersInitialDataPath => Path.Combine(InitialDataDire, "VideoChapters.json");

        public string DocumentResourcesRoot => Path.Combine(Root, "DocumentResources");
        public string AramashiDocumentRoot => Path.Combine(DocumentResourcesRoot, "Aramashi");
        public string RequestsDocumentDire => Path.Combine(AramashiDocumentRoot, "Requests");
        public string RequestsDocumentPath => Path.Combine(RequestsDocumentDire, "権利者の皆さまにお願いしたいこと.png");
        public string AramashiDocumentDire => Path.Combine(AramashiDocumentRoot, "Aramashi");
        public string OthersDocumentDire => Path.Combine(AramashiDocumentRoot, "Others");
        public string Others003DocumentDire => Path.Combine(OthersDocumentDire, "003");
        public string Others004DocumentDire => Path.Combine(OthersDocumentDire, "004");

        public string MediaResourcesRoot => Path.Combine(Root, "MediaResources");

        public string SlideResourcesRoot => Path.Combine(Root, "SlideResources");
        public string AramashiSlideDire => Path.Combine(SlideResourcesRoot, "Aramashi");
        public string OthersSlideDire => Path.Combine(SlideResourcesRoot, "Others");
    }
}
