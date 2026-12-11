using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp.Common.Models
{
    /// <summary>
    /// 動画のチャプターデータを保持するクラス。
    /// </summary>
    public partial class VideoChapterData : ObservableObject
    {
        /// <summary>
        /// 動画ID
        /// </summary>
        [ObservableProperty]
        private int videoId;

        /// <summary>
        /// チャプターID
        /// </summary>
        [ObservableProperty]
        private int chapterId;

        /// <summary>
        /// チャプタータイトル
        /// </summary>
        [ObservableProperty]
        private string title = string.Empty;

        /// <summary>
        /// チャプターの開始時間（ミリ秒）
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Start))]
        private long startMilliseconds;

        /// <summary>
        /// チャプターの開始時間（TimeSpan）
        /// </summary>
        public TimeSpan Start => TimeSpan.FromMilliseconds(StartMilliseconds);

        /// <summary>
        /// 作成日時
        /// </summary>
        [ObservableProperty]
        private DateTime createdAt;

        /// <summary>
        /// 更新日時
        /// </summary>
        [ObservableProperty]
        private DateTime updatedAt;
    }
}
