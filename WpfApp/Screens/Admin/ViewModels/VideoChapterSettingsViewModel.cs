using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Models;
using WpfApp.Screens.Admin.Views;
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
        private readonly IVideoRepository _videoRepos;
        private readonly IVideoChapterRepository _chapterRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 1;

        /// <summary>
        /// 動画情報
        /// </summary>
        private VideoData Video = new();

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
                if (video != null)
                {
                    Video = video;
                }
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
                    if (chapterEdit.StartMilliseconds > Video.DurationMilliseconds)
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
        private async Task InsertChapter()
        {
            // 新規登録用のモデルを作成する
            var chapter = new VideoChapterData();
            var chapterEdit = new VideoChapterEditData(chapter);

            // 開始時間の比較対象を作成する
            IReadOnlyCollection<VideoChapterData> existingChapters = 
                Chapters.Where(x => !x.IsStartMillisecondsOutOfRange).Select(x => x.ToVideoChapterData()).ToList();

            // 新規登録画面を開く
            var vm = new VideoChapterEditViewModel(chapterEdit, Video.DurationMilliseconds, existingChapters, true);
            var window = new VideoChapterEditWindow(vm);

            if (window.ShowDialog() == true)
            {
                var editedChapter = vm.Chapter;
                if (editedChapter == null)
                {
                    _message.ShowMessage($"チャプター情報を登録できません。");
                    return;
                }

                // レコード登録用のモデルを作成する
                var chapterInsert = editedChapter.ToVideoChapterData();
                // 動画IDを設定する
                chapterInsert.VideoId = Video.VideoId;
                // 作成日時、更新日時を設定する
                var now = DateTime.Now;
                chapterInsert.CreatedAt = now;
                chapterInsert.UpdatedAt = now;

                try
                {
                    // レコードを登録する
                    var chapterId = await _chapterRepos.InsertAndGetChapterIdAsync(chapterInsert);
                    // 採番されたチャプターIDを設定する
                    chapterInsert.ChapterId = chapterId;

                    // 一覧を更新する
                    var insertedChapter = new VideoChapterEditData(chapterInsert);
                    Chapters.Add(insertedChapter);
                    // 並べ替え
                    var sortedChapterList = Chapters.OrderBy(x => x.StartMilliseconds).ToList();
                    Chapters.Clear();
                    foreach (var sortedChapter in sortedChapterList)
                    {
                        Chapters.Add(sortedChapter);
                    }
                    SelectedChapter = insertedChapter;

                    _message.ShowMessage("チャプター情報を登録しました。");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("チャプター情報を登録できませんでした。");
                    Debug.WriteLine($"[ERROR] チャプター情報を登録できませんでした。ChapterId：{chapterInsert.ChapterId}");
                    Debug.WriteLine(ex);
                    throw;
                }
            }
        }

        /// <summary>
        /// チャプターを更新する。
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task UpdateChapter()
        {
            if (SelectedChapter == null) { return; }

            // 編集用のモデルを作成する
            var chapter = SelectedChapter.ToVideoChapterData();
            var chapterEdit = new VideoChapterEditData(chapter);
            chapterEdit.IsStartMillisecondsOutOfRange = SelectedChapter.IsStartMillisecondsOutOfRange;

            // 開始時間の比較対象を作成する
            IReadOnlyCollection<VideoChapterData> existingChapters =
                Chapters.Where(x => !x.IsStartMillisecondsOutOfRange).Select(x => x.ToVideoChapterData()).ToList();

            // 編集画面を開く
            var vm = new VideoChapterEditViewModel(chapterEdit, Video.DurationMilliseconds, existingChapters, false);
            var window = new VideoChapterEditWindow(vm);

            if (window.ShowDialog() == true)
            {
                var editedChapter = vm.Chapter;
                if (editedChapter == null)
                {
                    _message.ShowMessage($"チャプター情報を更新できません。");
                    return;
                }

                // レコード登録用のモデルを作成する
                var chapterUpdate = editedChapter.ToVideoChapterData();
                // 更新日時を設定する
                chapterUpdate.UpdatedAt = DateTime.Now;

                try
                {
                    // レコードを更新する
                    await _chapterRepos.UpdateAsync(chapterUpdate);

                    // 一覧を更新する
                    var target = Chapters.FirstOrDefault(x => x.ChapterId == chapterUpdate.ChapterId);
                    if (target == null)
                    {
                        LoadChapters();
                        SelectedChapter = Chapters.FirstOrDefault(x => x.ChapterId == chapterUpdate.ChapterId);
                    }
                    else
                    {
                        target.Title = chapterUpdate.Title;
                        target.StartMilliseconds = chapterUpdate.StartMilliseconds;
                        // 再生時間外フラグをfalseにする
                        target.IsStartMillisecondsOutOfRange = false;
                        // 並べ替え
                        var sortedChapterList = Chapters.OrderBy(x => x.StartMilliseconds).ToList();
                        Chapters.Clear();
                        foreach (var sortedChapter in sortedChapterList)
                        {
                            Chapters.Add(sortedChapter);
                        }
                        var updatedChapter = Chapters.FirstOrDefault(x => x.ChapterId == chapterUpdate.ChapterId);
                        if (updatedChapter == null)
                        {
                            SelectedChapter = null;
                        }
                        else
                        {
                            SelectedChapter = updatedChapter;
                        }
                    }
                    _message.ShowMessage("チャプター情報を更新しました。");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("チャプター情報を更新できませんでした。");
                    Debug.WriteLine($"[ERROR] チャプター情報を更新できませんでした。ChapterId：{chapterUpdate.ChapterId}");
                    Debug.WriteLine(ex);
                    throw;
                }
            }
        }

        /// <summary>
        /// チャプターを削除する。
        /// </summary>
        [RelayCommand]
        private async Task DeleteChapter()
        {
            if (SelectedChapter == null) { return; }
            if (SelectedChapter.StartMilliseconds == 0)
            {
                _message.ShowMessage($"このチャプターは削除できません。");
                return;
            }

            if (_message.ShowConfirm("選択したチャプターを削除します。\nよろしいですか？"))
            {
                var videoId = SelectedChapter.VideoId;
                var chapterId = SelectedChapter.ChapterId;

                try
                {
                    // レコードを削除する
                    await _chapterRepos.DeleteAsync(videoId, chapterId);
                    // 一覧を更新する
                    Chapters.Remove(SelectedChapter);
                    SelectedChapter = null;
                    _message.ShowMessage("チャプター情報を削除しました。");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("チャプター情報を削除できませんでした。");
                    Debug.WriteLine($"[ERROR] チャプター情報を削除できませんでした。ChapterId：{chapterId}");
                    Debug.WriteLine(ex);
                    throw;
                }
            }
        }

        [RelayCommand]
        private void GoBack()
        {
            _nav.GoBack();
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
        /// 管理メニュー画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminMainMenu()
        {
            var vm = new AdminMainMenuViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 管理資料画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminDocument()
        {
            var vm = new AdminDocumentViewModel(_nav, _dia, App.WorkRepository, App.WorkLandownerRepository, App.ButtonRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// アプリ全般設定画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminMenu()
        {
            var vm = new AdminMenuViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 管理資料設定画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAdminDocumentSettings()
        {
            var vm = new AdminDocumentSettingsViewModel(_nav, _dia);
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
        /// 資料一覧出力画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToDocumentList()
        {
            var vm = new DocumentListViewModel(_nav, _dia, App.ButtonRepository, App.WorkRepository, App.WorkLandownerRepository);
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
