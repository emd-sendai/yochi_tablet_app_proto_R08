using CommunityToolkit.Mvvm.ComponentModel;
using WpfApp.Common.Models;

namespace WpfApp.Screens.Admin.Models
{
    public partial class VideoChapterEditData : ObservableObject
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
        [NotifyPropertyChangedFor(nameof(TitleText))]
        private string title = string.Empty;

        /// <summary>
        /// チャプター開始時間（ミリ秒）
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Start))]
        [NotifyPropertyChangedFor(nameof(Hours))]
        [NotifyPropertyChangedFor(nameof(Minutes))]
        [NotifyPropertyChangedFor(nameof(Seconds))]
        [NotifyPropertyChangedFor(nameof(Milliseconds))]
        [NotifyPropertyChangedFor(nameof(StartText))]
        private long startMilliseconds;

        /// <summary>
        /// 開始位置が動画の総再生時間外かどうか（true:範囲外、false:範囲内）
        /// ViewModelで判定を行い設定する
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(WarningText))]
        private bool isStartMillisecondsOutOfRange = false;

        /// <summary>
        /// 一覧表示用チャプター開始時間
        /// </summary>
        public string StartText => $"{Start:hh\\:mm\\:ss\\.fff}";

        /// <summary>
        /// 一覧表示用警告文
        /// </summary>
        public string WarningText => IsStartMillisecondsOutOfRange ? "　！再生時間範囲外！" : string.Empty;

        /// <summary>
        /// 一覧表示用タイトル
        /// </summary>
        public string TitleText => "　" + Title;

        /// <summary>
        /// チャプター開始時間（TimeSpan）
        /// </summary>
        public TimeSpan Start => TimeSpan.FromMilliseconds(StartMilliseconds);

        /// <summary>
        /// 入力用チャプター開始時間（時）
        /// </summary>
        public long Hours
        {
            get => Start.Hours;
            set => UpdateStartMilliseconds(value, Minutes, Seconds, Milliseconds);
        }

        /// <summary>
        /// 入力用チャプター開始時間（分）
        /// </summary>
        public long Minutes
        {
            get => Start.Minutes;
            set => UpdateStartMilliseconds(Hours, value, Seconds, Milliseconds);
        }

        /// <summary>
        /// 入力用チャプター開始時間（秒）
        /// </summary>
        public long Seconds
        {
            get => Start.Seconds;
            set => UpdateStartMilliseconds(Hours, Minutes, value, Milliseconds);
        }

        /// <summary>
        /// 入力用チャプター開始時間（ミリ秒）
        /// </summary>
        public long Milliseconds
        {
            get => Start.Milliseconds;
            set => UpdateStartMilliseconds(Hours, Minutes, Seconds, value);
        }

        public VideoChapterEditData(VideoChapterData videoChapter)
        {
            VideoId = videoChapter.VideoId;
            ChapterId = videoChapter.ChapterId;
            Title = videoChapter.Title;
            StartMilliseconds = videoChapter.StartMilliseconds;
        }

        private void UpdateStartMilliseconds(long hours, long minutes, long seconds, long milliseconds)
        {
            long h = (long)TimeSpan.FromHours(hours).TotalMilliseconds;
            long m = (long)TimeSpan.FromMinutes(minutes).TotalMilliseconds;
            long s = (long)TimeSpan.FromSeconds(seconds).TotalMilliseconds;
            StartMilliseconds = h + m + s + milliseconds;
        }

        public VideoChapterData ToVideoChapterData()
        {
            return new VideoChapterData()
            {
                VideoId = this.VideoId,
                ChapterId = this.ChapterId,
                Title = this.Title,
                StartMilliseconds = this.StartMilliseconds
            };
        }

    }
}
