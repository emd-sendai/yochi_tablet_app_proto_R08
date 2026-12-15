using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Models;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Services;
using WpfApp.Shell.Models;
using WpfApp.Shell.Views.Header;
using WpfApp.Shell.Views.Sidebar;

namespace WpfApp.Screens.Admin.ViewModels
{
    /// <summary>
    /// VideoChapterSettingsView.xamlに対応するViewModel。
    /// 動画チャプター（統合版動画）画面での処理を行う。
    /// </summary>
    public partial class VideoChapterSettingsViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IVideoService _video;
        private readonly IVideoRepository _videoRepos;
        private readonly IVideoChapterRepository _chapterRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 1;

        /// <summary>
        /// 動画の総再生時間
        /// </summary>
        private long DurationMilliseconds;

        /// <summary>
        /// チャプター一覧
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<VideoChapterEditData> chapters = new();

        /// <summary>
        /// 選択されたチャプター（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private VideoChapterEditData? selectedChapter;

        public VideoChapterSettingsViewModel(NavigationService navigationService, IDialogService dialogService,
            IVideoRepository videoRepository, IVideoChapterRepository videoChapterRepository)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _videoRepos = videoRepository ?? throw new ArgumentNullException(nameof(videoRepository));
            _chapterRepos = videoChapterRepository ?? throw new ArgumentNullException(nameof(videoChapterRepository));
            _message = new MessageDialogService();
            _path = new AppPathService();
            _video = new VideoService();

            Title = "動画設定 - 動画チャプター（統合版動画）";

            LoadDurationMilliseconds();
            LoadChapters();
        }

        private async void LoadDurationMilliseconds()
        {
            try
            {
                // 統合版動画の総再生時間を取得する
                var video = await _videoRepos.GetByIdAsync(1);
                long durationMilliseconds = 0;
                if (video != null)
                {
                    durationMilliseconds = video.DurationMilliseconds;
                }
                DurationMilliseconds = durationMilliseconds;
            }
            catch (Exception)
            {
                Debug.WriteLine($"[ERROR] 動画の総再生時間の取得に失敗しました。");
                throw;
            }
        }

        private async void LoadChapters()
        {
            try
            {
                // 統合版動画のチャプターリストを取得する
                var chapters = await _chapterRepos.GetByVideoIdAsync(1);

                ObservableCollection<VideoChapterEditData> chapterEdits = new();

                if (chapters.Count <= 0)
                {
                    Chapters = chapterEdits;
                    return;
                }

                foreach (var chapter in chapters)
                {
                    var chapterEdit = new VideoChapterEditData(chapter);

                    // チャプター開始位置が総再生時間よりも大きい場合
                    if (chapterEdit.StartMilliseconds > DurationMilliseconds)
                    {
                        chapterEdit.IsStartMillisecondsOutOfRange = true;
                    }
                    chapterEdits.Add(chapterEdit);
                }
                // チャプター一覧を設定する
                Chapters = chapterEdits;
            }
            catch (Exception)
            {
                Debug.WriteLine($"[ERROR] チャプター一覧の取得に失敗しました。");
                throw;
            }
        }

        /// <summary>
        /// チャプターを新規登録する。
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private void InsertChapter()
        {

            // 新規登録画面に渡すときは新しいモデルを作成して渡す
            // 入力データが登録不可だった場合、もう一度新規登録に入力データを渡して画面を開く
            // 一覧の更新

            /*
            var chapterItemData = new ChapterItemData(new ChapterData());

            var editedChapterItem = await _dia.ShowDialogAsync<VideoChapterEditViewModel, ChapterItemData>(chapterItemData);

            if (editedChapterItem != null && ValidateChapter(editedChapterItem))
            {
                // 保存処理（チャプターデータにIDを設ける場合ここでID設定処理もする必要がある）
            }
            */
        }

        /// <summary>
        /// チャプターを更新する。
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private void UpdateChapter()
        {
            // 編集画面に渡すときは新しいモデルを作成して渡す
            // 一覧の更新前に再生時間外フラグをfalseにする

            /*
            if(SelectedChapterItem == null)
            {
                _message.ShowMessage($"チャプターを選択してください。");
                return;
            }

            var editedChapterItem = await _dia.ShowDialogAsync<VideoChapterEditViewModel, ChapterItemData>(SelectedChapterItem);

            if (editedChapterItem != null && ValidateChapter(editedChapterItem))
            {
                // 保存処理（新規保存になるのを防ぐためにチャプターデータ自体にIDを設けるか、処理用に一覧取得した際に内部IDを振る必要がある）
            }
            */
        }

        /// <summary>
        /// 入力されたチャプターが登録可能か判定する。
        /// </summary>
        /// <returns></returns>
        private bool CanChapterRegist()
        {
            bool result = false;

            // Startの値は既存チャプターとの重複不可
            // Startは動画の総再生時間未満であること（チャプター設定対象の動画データを取得して判定する必要がある）
            // Startは前後のチャプターのStartから５秒以上離れていること

            return result;
        }

        /// <summary>
        /// チャプターを削除する。
        /// </summary>
        [RelayCommand]
        private void DeleteChapter()
        {
            /*
            if (SelectedChapterItem == null)
            {
                _message.ShowMessage($"チャプターを選択してください。");
                return;
            }

            // 開始チャプター（00：00：0）は削除できない
            if (SelectedChapterItem.IsProtected)
            {
                _message.ShowMessage($"このチャプターは削除できません。");
                return;
            }
            // 削除処理
            */
        }

        [RelayCommand]
        private void GoBack()
        {
            _nav.GoBack();
        }

        /// <summary>
        /// 管理メニュー画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminMenu()
        {
            var vm = new AdminMenuViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// メインメニュー画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToMenu()
        {
            if (_message.ShowConfirm("メインメニューに戻ります。よろしいですか？"))
            {
                _nav.Navigate(new MenuViewModel(_nav, _dia));
            }
        }

        /// <summary>
        /// 管理資料画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminDocument()
        {
            var vm = new AdminDocumentViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 補償のあらまし設定画面に留まる。（バインドエラー防止用）
        /// </summary>
        [RelayCommand]
        private void GoToAramashiMenuSettings()
        {
        }

        /// <summary>
        /// 各種資料設定画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToDocumentMenuSettings()
        {
            var vm = new DocumentMenuSettingsViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 事業情報管理画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToWorkManagement()
        {
            var vm = new WorkManagementViewModel(_nav, _dia, App.WorkRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 地権者情報管理画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToLandownerManagement()
        {
            var vm = new LandownerManagementViewModel(_nav, _dia, App.LandownerRepository, App.WorkLandownerRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 事業実績管理画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToWorkLandownerManagement()
        {
            var vm = new WorkLandownerManagementViewModel(_nav, _dia, App.WorkRepository, App.WorkLandownerRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 管理者パスワード設定画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminPasswordSettings()
        {
            var vm = new AdminPasswordSettingsViewModel(_nav, _dia, App.AdminPasswordRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// データ初期化画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToDataInitialization()
        {
            var vm = new DataInitializationViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }
    }
}
