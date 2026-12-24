using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using WpfApp.Common.Models;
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
    public partial class DocumentListViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IFileService _file;
        private readonly IExcelExportService _excelExport;
        private readonly IButtonRepository _buttonRepos;
        private readonly IWorkRepository _workRepos;
        private readonly IWorkLandownerRepository _workLandownerRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 7;

        /* ファイル取得用情報 */
        // 補償のあらまし：用地補償の手順（Type:1）ボタンリスト
        private List<ButtonData> Type1Buttons = new();
        // 補償のあらまし：その他（Type:2）ボタンリスト
        private List<ButtonData> Type2Buttons = new();
        // 各種資料：事業全般資料（Type:3）ボタンリスト
        private List<ButtonData> Type3Buttons = new();
        // 各種資料：地権者個別資料（Type:4）ボタンリスト
        private List<ButtonData> Type4Buttons = new();
        // 管理資料：事業全般管理資料（Type:5）ボタンリスト
        private List<ButtonData> Type5Buttons = new();
        // 管理資料：地権者個別管理資料（Type:6）ボタンリスト
        private List<ButtonData> Type6Buttons = new();
        // 事業リスト
        private List<WorkData> Works = new();
        // 事業に紐づけられた地権者リスト
        private List<WorkLandownerData> WorkLandowners = new();

        /* 表示用 */
        [ObservableProperty]
        private ObservableCollection<FileItemData> aramashiFiles = new();

        [ObservableProperty]
        private ObservableCollection<FileItemData> documentWorkFiles = new();

        [ObservableProperty]
        private ObservableCollection<FileItemData> documentLandownerFiles = new();

        [ObservableProperty]
        private ObservableCollection<FileItemData> adminDocumentWorkFiles = new();

        [ObservableProperty]
        private ObservableCollection<FileItemData> adminDocumentLandownerFiles = new();

        [ObservableProperty]
        private int aramashiFilesCount;

        [ObservableProperty]
        private int documentWorkFilesCount;

        [ObservableProperty]
        private int documentLandownerFilesCount;

        [ObservableProperty]
        private int adminDocumentWorkFilesCount;

        [ObservableProperty]
        private int adminDocumentLandownerFilesCount;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanExport))]
        private bool isAramashiExpanderVisible = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanExport))]
        private bool isDocumentWorkExpanderVisible = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanExport))]
        private bool isDocumentLandownerExpanderVisible = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanExport))]
        private bool isAdminDocumentWorkExpanderVisible = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanExport))]
        private bool isAdminDocumentLandownerExpanderVisible = true;

        public bool CanExport => IsAramashiExpanderVisible || IsDocumentWorkExpanderVisible || IsDocumentLandownerExpanderVisible
            || IsAdminDocumentWorkExpanderVisible || IsAdminDocumentLandownerExpanderVisible;

        [ObservableProperty]
        private bool isProcessing = false;

        public DocumentListViewModel(NavigationService navigationService, IDialogService dialogService, 
            IButtonRepository buttonRepository, IWorkRepository workRepository, IWorkLandownerRepository workLandownerRepository)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _buttonRepos = buttonRepository ?? throw new ArgumentNullException(nameof(buttonRepository));
            _workRepos = workRepository ?? throw new ArgumentNullException(nameof(workRepository));
            _workLandownerRepos = workLandownerRepository ?? throw new ArgumentNullException(nameof(workLandownerRepository));
            _message = new MessageDialogService();
            _path = new AppPathService();
            _file = new FileService();
            _excelExport = new ExcelExportService();

            Title = "資料一覧出力";

            LoadButtons();
            LoadWorks();
            LoadWorkLandowners();
            GetAramashiFiles();
            GetWorkFiles();
            GetLandownerFiles();
        }

        private async void LoadButtons()
        {
            try
            {
                List<ButtonData> buttons = await _buttonRepos.GetAllAsync();

                foreach (var button in buttons)
                {
                    switch (button.Type)
                    {
                        case 1:
                            Type1Buttons.Add(button);
                            break;
                        case 2:
                            Type2Buttons.Add(button);
                            break;
                        case 3:
                            Type3Buttons.Add(button);
                            break;
                        case 4:
                            Type4Buttons.Add(button);
                            break;
                        case 5:
                            Type5Buttons.Add(button);
                            break;
                        case 6:
                            Type6Buttons.Add(button);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] ボタン情報の読み込みに失敗しました。");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
        }

        private async void LoadWorks()
        {
            var list = await _workRepos.GetAllAsync();
            Works = list;
        }

        private async void LoadWorkLandowners()
        {
            var list = await _workLandownerRepos.GetAllAsync();
            WorkLandowners = list;
        }

        private void GetAramashiFiles()
        {
            AramashiFiles.Clear();
            try
            {
                // 用地補償の手順（全体ファイル）
                // 処理用ボタンデータ(Type:0)を作成
                var buttonType0 = new ButtonData();
                buttonType0.Type = 0;
                buttonType0.Id = 0;
                buttonType0.Content = "用地補償の手順";
                // ファイルを取得する
                var buttonType0Files = _file.GetFilesWithLastWriteTime(_path.AramashiDocumentDire);
                if (buttonType0Files.Count > 0)
                {
                    foreach (var file in buttonType0Files)
                    {
                        var fileItem = new FileItemData(file, buttonType0);
                        AramashiFiles.Add(fileItem);
                    }
                }

                // 用地補償の手順（現時点では存在しない）
                foreach (var button in Type1Buttons)
                {
                    // ファイルを取得する
                    var path = _path.GetAramashiDocumentDire(button.FormattedId);
                    var files = _file.GetFilesWithLastWriteTime(path);

                    if (files.Count <= 0)
                    {
                        continue;
                    }

                    foreach (var file in files)
                    {
                        var fileItem = new FileItemData(file, button);
                        AramashiFiles.Add(fileItem);
                    }
                }
                // その他
                foreach (var button in Type2Buttons)
                {
                    // ファイルを取得する
                    var path = _path.GetOthersDocumentDire(button.FormattedId);
                    var files = _file.GetFilesWithLastWriteTime(path);

                    if (files.Count <= 0)
                    {
                        continue;
                    }

                    foreach (var file in files)
                    {
                        var fileItem = new FileItemData(file, button);
                        AramashiFiles.Add(fileItem);
                    }
                }
                // 件数を設定する
                AramashiFilesCount = AramashiFiles.Count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] 補償のあらましのファイルの読み込みに失敗しました。");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
        }

        private void GetWorkFiles()
        {
            DocumentWorkFiles.Clear();
            AdminDocumentWorkFiles.Clear();
            try
            {
                foreach (var work in Works)
                {
                    // 各種資料（事業全般資料）
                    foreach (var button in Type3Buttons)
                    {
                        // ファイルを取得する
                        var path = _path.GetDocumentWorkDocDire(work.FormattedWorkId, button.DocumentDireName);
                        var files = _file.GetFilesWithLastWriteTime(path);

                        if (files.Count <= 0)
                        {
                            continue;
                        }

                        foreach (var file in files)
                        {
                            var fileItem = new FileItemData(file, button, work);
                            DocumentWorkFiles.Add(fileItem);
                        }
                    }

                    // 管理資料（事業全般管理資料）
                    foreach (var button in Type5Buttons)
                    {
                        // ファイルを取得する
                        var path = _path.GetAdminDocumentWorkDocDire(work.FormattedWorkId, button.DocumentDireName);
                        var files = _file.GetFilesWithLastWriteTime(path);

                        if (files.Count <= 0)
                        {
                            continue;
                        }

                        foreach (var file in files)
                        {
                            var fileItem = new FileItemData(file, button, work);
                            AdminDocumentWorkFiles.Add(fileItem);
                        }
                    }
                }
                // 件数を設定する
                DocumentWorkFilesCount = DocumentWorkFiles.Count;
                AdminDocumentWorkFilesCount = AdminDocumentWorkFiles.Count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] 事業全般資料・事業全般管理資料のファイルの読み込みに失敗しました。");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
        }

        private void GetLandownerFiles()
        {
            DocumentLandownerFiles.Clear();
            AdminDocumentLandownerFiles.Clear();
            try
            {
                foreach (var workLandowner in WorkLandowners)
                {
                    // 各種資料（地権者個別資料）
                    foreach (var button in Type4Buttons)
                    {
                        var path = _path.GetDocumentLandownerDocDire(workLandowner.FormattedWorkId, workLandowner.FormattedLandownerId, 
                            button.DocumentDireName);
                        var files = _file.GetFilesWithLastWriteTime(path);

                        if (files.Count <= 0)
                        {
                            continue;
                        }

                        foreach (var file in files)
                        {
                            var fileItem = new FileItemData(file, button, workLandowner);
                            DocumentLandownerFiles.Add(fileItem);
                        }
                    }

                    // 各種資料（地権者個別資料）
                    foreach (var button in Type6Buttons)
                    {
                        var path = _path.GetAdminDocumentLandownerDocDire(workLandowner.FormattedWorkId, workLandowner.FormattedLandownerId,
                            button.DocumentDireName);
                        var files = _file.GetFilesWithLastWriteTime(path);

                        if (files.Count <= 0)
                        {
                            continue;
                        }

                        foreach (var file in files)
                        {
                            var fileItem = new FileItemData(file, button, workLandowner);
                            AdminDocumentLandownerFiles.Add(fileItem);
                        }
                    }
                }
                // 件数を設定する
                DocumentLandownerFilesCount = DocumentLandownerFiles.Count;
                AdminDocumentLandownerFilesCount = AdminDocumentLandownerFiles.Count;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] 地権者個別資料・地権者個別管理資料のファイルの読み込みに失敗しました。");
                Debug.WriteLine($"[ERROR] {ex}");
                throw;
            }
        }

        [RelayCommand]
        private async Task Export()
        {
            if (!CanExport) { return; }
            _message.ShowMessage("表示中の資料一覧をExcelファイルとして出力します。\n保存先を選択してください。");

            // 保存先選択ダイアログを作成
            var dig = new SaveFileDialog()
            {
                Title = "Excelファイルの保存",
                FileName = "用地交渉アプリ資料一覧.xlsx",
                Filter = "Excelファイル (*.xlsx)|*.xlsx",
                DefaultExt = ".xlsx",
                AddExtension = true,
            };
            if (dig.ShowDialog() != true) { return; }
            // 選択された保存先パスを取得する
            var path = dig.FileName;
            if (string.IsNullOrEmpty(path))
            {
                _message.ShowMessage("保存先が不正です。");
                return;
            }

            // 出力対象
            var fileItemsDictionary = new Dictionary<int, List<FileItemData>>();
            // 表示中の一覧を出力対象に設定する
            // 補償のあらまし
            if (IsAramashiExpanderVisible)
            {
                List<FileItemData> list = AramashiFiles.ToList();
                fileItemsDictionary.Add(1, list);
            }
            // 各種資料（事業全般資料）
            if (IsDocumentWorkExpanderVisible)
            {
                List<FileItemData> list = DocumentWorkFiles.ToList();
                fileItemsDictionary.Add(2, list);
            }
            // 各種資料（地権者個別資料）
            if (IsDocumentLandownerExpanderVisible)
            {
                List<FileItemData> list = DocumentLandownerFiles.ToList();
                fileItemsDictionary.Add(3, list);
            }
            // 各種資料（事業全般資料）
            if (IsAdminDocumentWorkExpanderVisible)
            {
                List<FileItemData> list = AdminDocumentWorkFiles.ToList();
                fileItemsDictionary.Add(4, list);
            }
            // 各種資料（地権者個別資料）
            if (IsAdminDocumentLandownerExpanderVisible)
            {
                List<FileItemData> list = AdminDocumentLandownerFiles.ToList();
                fileItemsDictionary.Add(5, list);
            }

            try
            {
                IsProcessing = true;

                await Task.Run(() =>
                {
                    // Excelファイルを出力する
                    _excelExport.ExportDocumentList(path, fileItemsDictionary);
                });

                _message.ShowMessage($"以下に出力したExcelファイルを保存しました。\n{path}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] 資料一覧ファイルの保存に失敗しました。");
                Debug.WriteLine($"[ERROR] {ex}");
                IsProcessing = false;
                _message.ShowMessage("資料一覧ファイルの出力に失敗しました。");
                throw;
            }
            finally
            {
                IsProcessing= false;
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
        /// 補償のあらまし設定画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAramashiMenuSettings()
        {
            var vm = new AramashiMenuSettingsViewModel(_nav, _dia);
            _nav.Navigate(vm);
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
        /// 資料一覧出力画面にとどまる。（バインドエラー防止用）
        /// </summary>
        [RelayCommand]
        private void GoToDocumentList()
        {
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
