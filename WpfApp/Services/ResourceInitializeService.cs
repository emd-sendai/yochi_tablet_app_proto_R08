using System.Diagnostics;
using System.IO;
using WpfApp.Interfaces;

namespace WpfApp.Services
{
    /// <summary>
    /// アプリ内で使用する初期ファイルの配置、削除を行うサービスクラス。
    /// </summary>
    public class ResourceInitializeService
    {
        private readonly IAppPathService _path;
        private readonly IResourcePathService _sourcePath;
        private readonly ILoggingService _log;
        private readonly IMessageDialogService _message;

        public ResourceInitializeService()
        {
            _path = new AppPathService();
            _sourcePath = new ResourcePathService();
            _log = new LoggingService();
            _message = new MessageDialogService();
        }

        /// <summary>
        /// sourceDirの内容をサブディレクトリごとtargetDirにコピーする
        /// </summary>
        /// <param name="sourceDir"></param>
        /// <param name="targetDir"></param>
        private void CopyDirectoryIfNotExists(string sourceDir, string targetDir)
        {
            // コピー先のディレクトリを作成する
            Directory.CreateDirectory(targetDir);

            // ファイルをコピーする
            foreach (var filePath in Directory.GetFiles(sourceDir))
            {
                var fileName = Path.GetFileName(filePath);
                var destFile = Path.Combine(targetDir, fileName);

                if (!File.Exists(destFile))
                {
                    File.Copy(filePath, destFile);
                }
            }

            // サブディレクトリを再帰コピーする
            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                var dirName = Path.GetFileName(subDir);
                var destSubDir = Path.Combine(targetDir, dirName);

                CopyDirectoryIfNotExists(subDir, destSubDir);
            }
        }

        /// <summary>
        /// 初期ファイルのうち必須ファイルが存在しない場合はLocalAppDataにコピーする
        /// </summary>
        public void EnsureRequiredResources()
        {
            // データベースファイル
            CopyFileIfNotExists(_sourcePath.DatabasePath, _path.DatabaseDire, _path.DatabasePath);
            // リンクから直接参照されるPDFファイル
            // 補償のあらまし - その他3
            CopyDirectoryIfNotExists(_sourcePath.Others003PdfDire, _path.Others003DocumentDire);
            // 補償のあらまし - その他4
            CopyDirectoryIfNotExists(_sourcePath.Others004PdfDire, _path.Others004DocumentDire);

            // 動画関連ファイル（動画編集機能実装後はチャプターファイルのみとする）
            CopyDirectoryIfNotExists(_sourcePath.MediaResourcesRoot, _path.MediaResourcesRoot);
            // 動画チャプター設定ファイル
            //CopyFileIfNotExists(_sourcePath.MediaMeinAramashiChapterPath, _path.MediaMeinAramashiDire, _path.MediaMeinAramashiChapterPath);

            // 補償のあらましスライドファイル（スライド編集機能実装後に見直しの必要あり）
            CopyDirectoryIfNotExists(_sourcePath.SlideResourcesRoot, _path.SlideResourcesRoot);
        }

        /// <summary>
        /// targetPathが存在しない場合はsourcePathをコピーする
        /// </summary>
        /// <param name="sourcePath"></param>
        /// <param name="targetDire"></param>
        /// <param name="targetPath"></param>
        private void CopyFileIfNotExists(string sourcePath, string targetDire, string targetPath)
        {
            // 必須ファイルが存在する場合コピーしない
            if (File.Exists(targetPath)) { return; }

            // コピー先のディレクトリを作成する
            Directory.CreateDirectory(targetDire);
            // ファイルをコピーする
            File.Copy(sourcePath, targetPath);
        }

        /// <summary>
        /// アプリを初期化する（アンインストール用）
        /// </summary>
        public void CleanupResources()
        {
            if (!Directory.Exists(_path.DocumentResourcesRoot) && !Directory.Exists(_path.SlideResourcesRoot)
                && !Directory.Exists(_path.DataDire) && !Directory.Exists(_path.LogsDire))
            {
                _message.ShowMessage("既にデータが初期化されています。");
                return;
            }

            try
            {
                if (Directory.Exists(_path.DocumentResourcesRoot))
                {
                    Directory.Delete(_path.DocumentResourcesRoot, true);
                }
                if (Directory.Exists(_path.SlideResourcesRoot))
                {
                    Directory.Delete(_path.SlideResourcesRoot, true);
                }
                if (Directory.Exists(_path.DataDire))
                {
                    Directory.Delete(_path.DataDire, true);
                }
                if (Directory.Exists(_path.LogsDire))
                {
                    Directory.Delete(_path.LogsDire, true);
                }
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"[ERROR] アプリ内のファイルが使用中か読み取り専用のためディレクトリを削除できません");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                Debug.WriteLine($"[ERROR] アクセス権が不足しているためディレクトリを削除できません");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] ディレクトリを削除できませんでした");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
        }
    }
}
