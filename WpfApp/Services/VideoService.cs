using MediaInfo.Analysis;
using System.IO;
using WpfApp.Common.Enums;
using WpfApp.Common.ViewModels;
using WpfApp.Common.Views;
using WpfApp.Interfaces;

namespace WpfApp.Services
{
    /// <summary>
    /// アプリ内の動画ファイルやチャプター設定ファイルのパスの取得を行うサービスクラス。
    /// （動画ファイルの差し替えやチャプター設定ファイルの編集処理については作成中）
    /// </summary>
    public class VideoService : IVideoService
    {
        private void OpenVideo(string path, VideoCategory category)
        {
            var vm = new VideoPlayerViewModel(path, category);
            var window = new VideoPlayerWindow(vm);
            window.Show();
        }

        public void OpenAramashiMainVideo(string path)
        {
            OpenVideo(path, VideoCategory.Main);
        }

        public void OpenAramashiPartVideo(string path)
        {
            OpenVideo(path, VideoCategory.Parts);
        }

        public void OpenDocumentVideo(string path)
        {
            OpenVideo(path, VideoCategory.Document);
        }

        public async Task<long?> GetDurationAsync(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("動画ファイルが存在しません", path);
            }

            var anlyzer = MediaInfoAnalyzer.CreateDefault();
            var ret = await anlyzer.AnalyzeAsync(path);

            if (ret == null)
            {
                return null;
            }
            return checked((long)ret.General.Duration.TotalMilliseconds);
        }
    }
}
