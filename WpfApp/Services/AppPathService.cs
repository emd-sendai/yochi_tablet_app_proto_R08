using System.IO;
using WpfApp.Interfaces;

namespace WpfApp.Services
{
    /// <summary>
    /// アプリ内処理で使用するディレクトリ、ファイルのパスや状態を取得するサービスクラス。
    /// </summary>
    public class AppPathService : IAppPathService
    {
        /// <summary>
        /// LocalAppData内の専用フォルダ（インストーラで作成）
        /// </summary>
        public string AppRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YouchiNegoProto", "YouchiNego");


        public string LogsDire => Path.Combine(AppRoot, "Logs");

        public string AppResourcesRoot => Path.Combine(AppRoot, "AppResources");
        // テスト用
        //public string AppResourcesRoot => AppDomain.CurrentDomain.BaseDirectory;

        public string DatabaseDire => Path.Combine(AppResourcesRoot, "Database");
        public string DatabasePath => Path.Combine(DatabaseDire, "YouchiNego.db");

        public string DataDire => Path.Combine(AppResourcesRoot, "Data");
        public string SignatureDire => Path.Combine(DataDire, "Signature"); // 地権者ごとに保存可能とする場合、パス調整予定


        public string DocumentResourcesRoot => Path.Combine(AppResourcesRoot, "DocumentResources");

        public string AramashiDocumentRoot => Path.Combine(DocumentResourcesRoot, "Aramashi");

        public string RequestsDocumentDire => Path.Combine(AramashiDocumentRoot, "Requests");
        public string RequestsDocumentPath => Path.Combine(RequestsDocumentDire, "権利者の皆さまにお願いしたいこと.png");

        public string AramashiDocumentDire => Path.Combine(AramashiDocumentRoot, "Aramashi");

        public string GetAramashiDocumentDire(string formattedId) // 現時点では格納資料なし
        {
            return Path.Combine(AramashiDocumentDire, formattedId);
        }

        public string OthersDocumentDire => Path.Combine(AramashiDocumentRoot, "Others");

        public string GetOthersDocumentDire(string formattedId)
        {
            return Path.Combine(OthersDocumentDire, formattedId);
        }

        /// <summary>
        /// 他画面のリンクから直接参照されているパス。
        /// </summary>
        private readonly HashSet<string> _linkedPathsInOtherView;

        public string Others002DocumentDire => Path.Combine(OthersDocumentDire, "002");

        public string Others003DocumentDire => Path.Combine(OthersDocumentDire, "003");

        public string Others004DocumentDire => Path.Combine(OthersDocumentDire, "004");

        public string Others005DocumentDire => Path.Combine(OthersDocumentDire, "005");


        public string DocumentRoot => Path.Combine(DocumentResourcesRoot, "Documents");

        public string GetDocumentWorkDire(string formattedWorkId)
        {
            return Path.Combine(DocumentRoot, formattedWorkId);
        }

        public string GetDocumentWorkDocDire(string formattedWorkId, string buttonFolderName)
        {
            return Path.Combine(DocumentRoot, formattedWorkId, "Works", buttonFolderName);
        }

        public string GetDocumentLandownerDire(string formattedWorkId, string formattedLandownerId)
        {
            return Path.Combine(DocumentRoot, formattedWorkId, "Landowners", formattedLandownerId);
        }

        public string GetDocumentLandownerDocDire(string formattedWorkId, string formattedLandownerId, string buttonFolderName)
        {
            return Path.Combine(DocumentRoot, formattedWorkId, "Landowners", formattedLandownerId, buttonFolderName);
        }

        public string AdminDocumentRoot => Path.Combine(DocumentResourcesRoot, "AdminDocuments");

        public string GetAdminDocumentWorkDire(string formattedWorkId)
        {
            return Path.Combine(AdminDocumentRoot, formattedWorkId);
        }

        public string GetAdminDocumentWorkDocDire(string formattedWorkId, string buttonFolderName)
        {
            return Path.Combine(AdminDocumentRoot, formattedWorkId, "Works", buttonFolderName);
        }

        public string GetAdminDocumentLandownerDire(string formattedWorkId, string formattedLandownerId)
        {
            return Path.Combine(AdminDocumentRoot, formattedWorkId, "Landowners", formattedLandownerId);
        }

        public string GetAdminDocumentLandownerDocDire(string formattedWorkId, string formattedLandownerId, string buttonFolderName)
        {
            return Path.Combine(AdminDocumentRoot, formattedWorkId, "Landowners", formattedLandownerId, buttonFolderName);
        }

        public string MediaResourcesRoot => Path.Combine(AppResourcesRoot, "MediaResources");

        public string MediaAramashiRoot => Path.Combine(MediaResourcesRoot, "Aramashi");

        public string MediaMeinAramashiDire => Path.Combine(MediaAramashiRoot, "Main");

        public string MediaMeinAramashiPath => Path.Combine(MediaMeinAramashiDire, "用地補償のあらまし.mp4");

        public string MediaPartsDire => Path.Combine(MediaAramashiRoot, "Parts");

        public string GetMediaPartsPath(int partIndex)
        {
            string partName = partIndex.ToString("D2");
            string fileName = $"S{partName}.mp4";
            return Path.Combine(MediaPartsDire, fileName);
        }


        public string SlideResourcesRoot => Path.Combine(AppResourcesRoot, "SlideResources");

        public string AramashiSlideDire => Path.Combine(SlideResourcesRoot, "Aramashi");

        public string OthersSlideDire => Path.Combine(SlideResourcesRoot, "Others");

        public string OthersSlide001Path => Path.Combine(OthersSlideDire, "slides_others001.json");

        public string OthersSlide002Path => Path.Combine(OthersSlideDire, "slides_others002.json");

        public string OthersSlide003Path => Path.Combine(OthersSlideDire, "slides_others003.json");

        public string OthersSlide004Path => Path.Combine(OthersSlideDire, "slides_others004.json");


        public string TempDire => Path.Combine(AppResourcesRoot, "Temp");


        public AppPathService()
        {
            _linkedPathsInOtherView = GetlinkedPathsInOtherView();
        }

        /// <summary>
        /// pathの形式を標準化する。
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string NormalizePath(string path)
        {
            return Path.GetFullPath(path)
           .TrimEnd(Path.DirectorySeparatorChar)
           .ToUpperInvariant();
        }

        /// <summary>
        /// 他画面のリンクから直接参照されているパスを取得する。
        /// （現在は直に定義しているため、補償のあらましページ編集機能の作成時には改良が必要）
        /// </summary>
        /// <returns></returns>
        private HashSet<string> GetlinkedPathsInOtherView()
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                NormalizePath(RequestsDocumentPath),
                NormalizePath(Path.Combine(Others003DocumentDire, "国土交通省の公共用地の取得に伴う損失補償基準.pdf")),
                NormalizePath(Path.Combine(Others003DocumentDire, "国土交通省の公共用地の取得に伴う損失補償基準の運用方針.pdf")),
                NormalizePath(Path.Combine(Others003DocumentDire, "国土交通省損失補償取扱要領.pdf")),
                NormalizePath(Path.Combine(Others004DocumentDire, "所有者の所在の把握が難しい土地に関する探索・利活用のためのガイドライン.pdf")),
            };
        }

        /// <summary>
        /// 指定されたfilePathが削除可能か判定し、その結果を返す。
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public bool CanDelete(string filePath)
        {
            // 他画面から直接参照されている場合
            if (_linkedPathsInOtherView.Contains(NormalizePath(filePath)))
            {
                // 削除不可
                return false;
            }
            // それ以外の場合
            else
            {
                // 削除可能
                return true;
            }
        }

        /// <summary>
        /// 用地補償の手順の番号からスライドデータファイルのパスを取得する。
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetAramashiSlidePath(int index)
        {
            return Path.Combine(AramashiSlideDire, $"slides_aramashi{index}.json");
        }
    }
}
