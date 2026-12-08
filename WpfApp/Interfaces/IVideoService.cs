using System.Collections.ObjectModel;
using WpfApp.Common.Models;
using WpfApp.Screens.Admin.Models;
using static WpfApp.Common.ViewModels.VideoPlayerViewModel;


namespace WpfApp.Interfaces
{
    /// <summary>
    /// 動画ファイルやチャプターのパスを取得、編集を行うためのインターフェース。
    /// </summary>
    public interface IVideoService
    {
        void OpenVideo(string path);

        string GetVideoFilePath(string direPath);

        IReadOnlyList<Chapter> GetVideoChapterList(string path);

        ObservableCollection<ChapterItemData> GetVideoChapterDatas(string path);

        //void ChangeVideoFile(VideoData data, string sourceFilePath);

        void ClearChapter(string path);
    }
}
