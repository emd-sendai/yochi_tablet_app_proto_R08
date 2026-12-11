using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp.Common.Models
{
    /// <summary>
    /// 補償のあらましのチャプターが設定可能な動画ファイルのデータを保持するクラス。
    /// </summary>
    public partial class VideoData : ObservableObject
    {
        /// <summary>
        /// 動画ID
        /// </summary>
        [ObservableProperty]
        private int videoId;

        /// <summary>
        /// 動画の総再生時間（ミリ秒）
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Duration))]
        private long durationMilliseconds;

        /// <summary>
        /// 動画の総再生時間（TimeSpan）
        /// </summary>
        public TimeSpan Duration => TimeSpan.FromMilliseconds(DurationMilliseconds);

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
