using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Enums;
using WpfApp.Screens.Admin.Extensions;
using WpfApp.Screens.Admin.Models;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Services;
using WpfApp.Shell.Models;
using WpfApp.Shell.Views.Header;
using WpfApp.Shell.Views.Sidebar;

namespace WpfApp.Screens.Admin.ViewModels
{
    /// <summary>
    /// VideoFileSettingsView.xamlに対応するViewModel。
    /// 動画ファイル設定画面での処理を行う。
    /// </summary>
    public partial class VideoFileSettingsViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IFileService _file;
        private readonly IVideoService _video;
        private readonly IButtonRepository _buttonRepos;
        private readonly IVideoRepository _videoRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 1;

        /// <summary>
        /// 動画データ一覧
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<VideoItemData> videos = new();

        /// <summary>
        /// 選択された動画データ（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private VideoItemData? selectedVideo;

        [ObservableProperty]
        private bool isProcessing = false;

        public VideoFileSettingsViewModel(NavigationService navigationService, IDialogService dialogService,
            IButtonRepository buttonRepository, IVideoRepository videoRepository)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _buttonRepos = buttonRepository ?? throw new ArgumentNullException(nameof(buttonRepository));
            _videoRepos = videoRepository ?? throw new ArgumentNullException(nameof(videoRepository));
            _message = new MessageDialogService();
            _path = new AppPathService();
            _file = new FileService();
            _video = new VideoService();

            Title = "動画設定 - 動画ファイル";
            LoadVideos();
        }

        private async void LoadVideos()
        {
            Videos.Clear();
            // 差し替え時用の仮Id
            int itemId = 1;

            // 統合版動画
            var main = new VideoItemData()
            {
                ItemId = itemId++, // 仮Id : 1
                Label = "補償のあらまし（統合版動画）",
                FilePath = _path.MediaMeinAramashiPath
            };
            Videos.Add(main);

            // 個別動画
            // ボタンリストを取得
            var aramashiButtons = await _buttonRepos.GetButtonsAsync(1);
            var otherButtons = await _buttonRepos.GetButtonsAsync(2);
            // 用地補償の手順1～10
            foreach (var button in aramashiButtons)
            {
                var part = new VideoItemData()
                {
                    ItemId = itemId++,
                    Label = button.SidebarLabelText,
                    FilePath = _path.GetMediaPartsPath(button.Id)
                };
                Videos.Add(part);
            }
            // その他1、2のみ
            foreach (var button in otherButtons)
            {
                if (button.Id == 1 || button.Id == 2)
                {
                    var part = new VideoItemData()
                    {
                        ItemId = itemId++,
                        Label = button.SidebarLabelText,
                        FilePath = _path.GetMediaPartsPath(button.Id + 10)
                    };
                    Videos.Add(part);
                }
            }
        }

        /// <summary>
        /// 選択された動画ファイルの内容をローカルフォルダから選択した動画ファイル（.mp4）で上書きする。
        /// </summary>
        [RelayCommand]
        private async Task Overwrite()
        {
            if (SelectedVideo == null) { return; }

            _message.ShowMessage($"ローカルフォルダから動画ファイル（.mp4）を選択してください。（単一選択）");

            var dlg = new OpenFileDialog
            {
                Title = "動画ファイルを選択",
                Filter = "動画ファイル (*.mp4)|*.mp4",
                Multiselect = false
            };

            bool? result = dlg.ShowDialog();
            var inputedPath = string.Empty;

            if (result == true)
            {
                IsProcessing = true;
                inputedPath = dlg.FileName;
            }
            else
            {
                return;
            }

            if (string.IsNullOrEmpty(inputedPath))
            {
                IsProcessing = false;
                return;
            }

            string path = SelectedVideo.FilePath;

            try
            {
                try
                {
                    if (!File.Exists(path))
                    {
                        Debug.WriteLine($"[ERROR] 差し替え対象の動画ファイルが存在しません。");
                        Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                        _message.ShowMessage($"差し替え対象の動画ファイルが存在しません。");
                        return;
                    }
                    _file.UpdateFile(inputedPath, path);
                }
                catch (FileNotFoundException ex)
                {
                    Debug.WriteLine($"[ERROR] {FileAddFailureReason.FileNotFound.GetErrorMessage()}");
                    Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                    Debug.WriteLine(ex);
                    IsProcessing = false;
                    _message.ShowMessage($"{FileAddFailureReason.FileNotFound.GetErrorMessage()}");
                    return;
                }
                catch (DirectoryNotFoundException ex)
                {
                    Debug.WriteLine($"[ERROR] {FileAddFailureReason.DirectoryNotFound.GetErrorMessage()}");
                    Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                    Debug.WriteLine(ex);
                    IsProcessing = false;
                    _message.ShowMessage($"{FileAddFailureReason.DirectoryNotFound.GetErrorMessage()}");
                    return;
                }
                catch (UnauthorizedAccessException ex)
                {
                    Debug.WriteLine($"[ERROR] {FileAddFailureReason.UnauthorizedAccess.GetErrorMessage()}");
                    Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                    Debug.WriteLine(ex);
                    IsProcessing = false;
                    _message.ShowMessage($"{FileAddFailureReason.UnauthorizedAccess.GetErrorMessage()}");
                    return;
                }
                catch (PathTooLongException ex)
                {
                    Debug.WriteLine($"[ERROR] {FileAddFailureReason.PathTooLong.GetErrorMessage()}");
                    Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                    Debug.WriteLine(ex);
                    IsProcessing = false;
                    _message.ShowMessage($"{FileAddFailureReason.PathTooLong.GetErrorMessage()}");
                    return;
                }
                catch (IOException ex)
                {
                    Debug.WriteLine($"[ERROR] {FileAddFailureReason.IO.GetErrorMessage()}");
                    Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                    Debug.WriteLine(ex);
                    IsProcessing = false;
                    _message.ShowMessage($"{FileAddFailureReason.IO.GetErrorMessage()}");
                    return;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ERROR] {FileAddFailureReason.Others.GetErrorMessage()}");
                    Debug.WriteLine($"[ERROR] inputedPath : {inputedPath}");
                    Debug.WriteLine(ex);
                    IsProcessing = false;
                    _message.ShowMessage($"{FileAddFailureReason.Others.GetErrorMessage()}");
                    return;
                }
                Debug.WriteLine($"[DEBUG] 動画ファイルの内容を差し替えました。path : {path}");
                var message = "以下の動画を差し替えました。\n" + SelectedVideo.Label;

                // 統合版動画の場合
                if (SelectedVideo.ItemId == 1)
                {
                    try
                    {
                        Debug.WriteLine($"[DEBUG] 差し替え後の動画ファイルの総再生時間を取得します。");
                        Debug.WriteLine($"[DEBUG] path : {path}");
                        var durationMilliseconds = await _video.GetDurationAsync(path);

                        if (!durationMilliseconds.HasValue)
                        {
                            throw new Exception("動画ファイルの総再生時間を取得できませんでした。");
                        }
                        Debug.WriteLine($"[DEBUG] 差し替え後の動画の総再生時間 : {durationMilliseconds.Value}");

                        // 更新用のモデルを作成する
                        var video = new VideoData()
                        {
                            VideoId = 1, // 統合版動画
                            DurationMilliseconds = durationMilliseconds.Value,
                            UpdatedAt = DateTime.Now
                        };
                        // レコードを更新する
                        await _videoRepos.UpdateAsync(video);
                        IsProcessing = false;
                        Debug.WriteLine($"[DEBUG] 統合版動画の総再生時間情報を更新しました。VideoId : 1");
                        _message.ShowMessage(message + "\n※チャプター設定を確認してください。");
                    }
                    catch (Exception)
                    {
                        IsProcessing = false;
                        _message.ShowMessage(message + "\nただし、アプリ内部で使用する動画の情報を正常に更新できませんでした。" +
                            "\n※チャプター設定を確認してください。");
                        throw;
                    }
                }
                // それ以外の場合
                else
                {
                    IsProcessing = false;
                    _message.ShowMessage(message);
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                IsProcessing = false;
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
