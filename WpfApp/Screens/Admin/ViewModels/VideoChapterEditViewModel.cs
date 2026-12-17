using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp.Common.Models;
using WpfApp.Screens.Admin.Models;

namespace WpfApp.Screens.Admin.ViewModels
{
    /// <summary>
    /// VideoChapterEditWindow.xamlに対応するViewModel。
    /// 動画チャプター新規登録・編集画面での処理を行う。
    /// </summary>
    public partial class VideoChapterEditViewModel : ObservableObject
    {
        public event Action? FocusTitleRequested;
        public event Action? ConfirmRequested;
        public event Action? CancelRequested;

        private readonly long _durationMilliseconds;
        private readonly IReadOnlyCollection<VideoChapterData> _existingChapters;
        private readonly bool _isInsertMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotFirstChapterMode))]
        private bool isFirstChapterMode = false;

        public bool IsNotFirstChapterMode => !IsFirstChapterMode;

        public string DurationHintText { get; } = string.Empty;

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private VideoChapterEditData chapter;

        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private bool isStartError = false;

        [ObservableProperty]
        private bool isTitleError = false;

        public VideoChapterEditViewModel(VideoChapterEditData chapter, long durationMilliseconds, 
            IReadOnlyCollection<VideoChapterData> existingChapters, bool isInsertMode)
        {
            Chapter = chapter;
            _durationMilliseconds = durationMilliseconds;
            _existingChapters = existingChapters;
            _isInsertMode = isInsertMode;

            var duration = TimeSpan.FromMilliseconds(_durationMilliseconds);

            if (_isInsertMode)
            {
                WindowTitle = "動画チャプター新規登録";
                DurationHintText = $"※動画総再生時間【{duration:hh\\:mm\\:ss\\.fff}】";
            }
            else
            {
                WindowTitle = "動画チャプター編集";
                // 開始チャプター（開始位置編集不可）の場合
                if (Chapter.StartMilliseconds == 0L)
                {
                    IsFirstChapterMode = true;
                    DurationHintText = $"※編集不可";
                }
                // それ以外の場合
                else
                {

                    DurationHintText = $"※動画総再生時間【{duration:hh\\:mm\\:ss\\.fff}】";
                }
            }
        }

        private void ClearErrorMessage()
        {
            ErrorMessage = string.Empty;
            IsStartError = false;
            IsTitleError = false;
        }

        private string? ValidateChapterStartMilliseconds(long newStartMilliseconds, int? excludeChapterId = null)
        {
            if (newStartMilliseconds < 0)
            {
                return "開始時間に0未満は設定できません。";
            }

            if (newStartMilliseconds >= _durationMilliseconds)
            {
                return "動画総再生時間未満の開始時間を入力してください。";
            }

            var otherChapters = _existingChapters.Where(x => x.ChapterId != excludeChapterId).OrderBy(x => x.StartMilliseconds).ToList();

            foreach (var chapter in otherChapters)
            {
                long difference = Math.Abs(chapter.StartMilliseconds - newStartMilliseconds);

                if (difference == 0)
                {
                    return "既存のチャプターと異なる開始時間を入力してください。";
                }
                if (difference < 5000)
                {
                    return "既存のチャプターから5秒以上離れた開始時間を入力してください。";
                }
            }
            return null;
        }

        [RelayCommand]
        private void Confirm()
        {
            ClearErrorMessage();

            // 開始チャプターモード以外の場合
            if (IsNotFirstChapterMode)
            {
                string? errorMessage = string.Empty;
                // 新規登録モードの場合
                if (_isInsertMode)
                {
                    errorMessage = ValidateChapterStartMilliseconds(Chapter.StartMilliseconds);
                }
                // 編集モードの場合
                else
                {
                    errorMessage = ValidateChapterStartMilliseconds(Chapter.StartMilliseconds, Chapter.ChapterId);
                }

                // 開始時間が登録不可の場合
                if (errorMessage != null)
                {
                    IsStartError = true;
                    ErrorMessage = errorMessage;
                    return;
                }
            }

            // タイトルが空文字やスペースのみの場合
            if (string.IsNullOrWhiteSpace(Chapter.Title))
            {
                IsTitleError = true;
                FocusTitleRequested?.Invoke();
                ErrorMessage = "タイトルを1文字以上入力してください。（スペースのみ不可）";
                return;
            }

            ConfirmRequested?.Invoke();
        }



        [RelayCommand]
        private void Cancel()
        {
            CancelRequested?.Invoke();
        }
    }
}
