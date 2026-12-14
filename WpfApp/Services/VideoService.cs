using MediaInfo.Analysis;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using WpfApp.Common.Enums;
using WpfApp.Common.Models;
using WpfApp.Common.ViewModels;
using WpfApp.Common.Views;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Models;
using static WpfApp.Common.ViewModels.VideoPlayerViewModel;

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

        /// <summary>
        /// チャプターデータを編集用の形式（ChapterItemData）で取得する。（作成中）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public ObservableCollection<ChapterItemData> GetVideoChapterDatas(string path)
        {
            if (!File.Exists(path)) return new ObservableCollection<ChapterItemData>();

            var json = File.ReadAllText(path);
            var list = JsonSerializer.Deserialize<List<ChapterData>>(json, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ChapterData>();
            Debug.WriteLine($"[DEBUG] チャプターを読み込みました: {path}");

            return new ObservableCollection<ChapterItemData>(
                list.OrderBy(c => c.Start)
                    .Select(c => new ChapterItemData(c)));
        }

        /// <summary>
        /// チャプター設定データを初期化する。（作成中）
        /// 動画ファイル差し替え時に実行予定。
        /// </summary>
        /// <param name="path"></param>
        public void ClearChapter(string path)
        {
            if (!File.Exists(path)) { return; }

            var chapter = new List<ChapterData>()
            {
                new ChapterData { Title = "Start", Start = 0, IsProtected = true }  // 初期値（開始チャプターのみ）
            };

            // チャプター設定を初期化する
            File.WriteAllText(path, JsonSerializer.Serialize(chapter, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
