using System.Collections.ObjectModel;
using WpfApp.Screens.Admin.Models;
using static WpfApp.Common.ViewModels.VideoPlayerViewModel;


namespace WpfApp.Interfaces
{
    /// <summary>
    /// 動画ファイルやチャプターのパスを取得、編集を行うためのインターフェース。
    /// </summary>
    public interface IVideoService
    {
        void OpenAramashiMainVideo(string path);

        void OpenAramashiPartVideo(string path);

        void OpenDocumentVideo(string path);

        Task<long?> GetDurationAsync(string path);

        ObservableCollection<ChapterItemData> GetVideoChapterDatas(string path);

        void ClearChapter(string path);
    }
}
