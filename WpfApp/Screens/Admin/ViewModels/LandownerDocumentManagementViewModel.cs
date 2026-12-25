using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Services;
using WpfApp.Shell.Models;
using WpfApp.Shell.Views.Header;
using WpfApp.Shell.Views.Sidebar;

namespace WpfApp.Screens.Admin.ViewModels
{
    public partial class LandownerDocumentManagementViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IButtonRepository _buttonRepos;
        private readonly IWorkLandownerRepository _workLandownerRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 101;

        /// <summary>
        /// 事業一覧
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<WorkData> works = new();

        /// <summary>
        /// 選択中の事業（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private WorkData? selectedWork;

        /// <summary>
        /// 資料項目一覧
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ButtonData> documents = new();

        /// <summary>
        /// 選択中のボタン（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private ButtonData? selectedDocument;

        /// <summary>
        /// 事業に紐付けられた地権者リスト
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<LandownerData> workLandowners = new();

        /// <summary>
        /// 選択中の地権者（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private LandownerData? selectedLandowner;

        public LandownerDocumentManagementViewModel(NavigationService navigationService, IDialogService dialogService,
            IWorkLandownerRepository workLandownerRepository, IButtonRepository buttonRepository, 
            ObservableCollection<WorkData> works, WorkData selectedWork, int selectedMode, string title)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _buttonRepos = buttonRepository ?? throw new ArgumentNullException(nameof(buttonRepository));
            _workLandownerRepos = workLandownerRepository ?? throw new ArgumentNullException(nameof(workLandownerRepository));
            _message = new MessageDialogService();
            _path = new AppPathService();

            SelectedMode = selectedMode;
            Title = $"資料ファイル設定 - {title}";

            Works = works;
            SelectedWork = selectedWork;
            LoadWorkButtons();
        }

        private async void LoadWorkButtons()
        {
            int buttonType = 0;
            if (SelectedMode == 0)
            {
                buttonType = 6;
            }
            else if (SelectedMode == 2)
            {
                buttonType = 4;
            }
            else
            {
                Debug.WriteLine($"[ERROR] SelectedModeが不正のため項目一覧を表示できません。SelectedMode : {SelectedMode}");
                return;
            }
            var list = await _buttonRepos.GetButtonsAsync(buttonType);
            Documents = new ObservableCollection<ButtonData>(list);
        }

        private async void LoadWorkLandowners(int workId)
        {
            var list = await _workLandownerRepos.GetLandownersByWorkIdAsync(workId);
            WorkLandowners = new ObservableCollection<LandownerData>(list);
        }

        partial void OnSelectedWorkChanged(WorkData? oldValue, WorkData? newValue)
        {
            // 選択中の事業が変更され、変更後の値がnullではない場合
            if (oldValue != newValue && newValue != null)
            {
                LoadWorkLandowners(newValue.WorkId);
                SelectedLandowner = null;
            }
        }

        [RelayCommand]
        private void Select()
        {
            if (SelectedWork == null) { return; }
            if (SelectedLandowner == null) { return; }
            if (SelectedDocument == null) { return; }

            var direPath = string.Empty;

            if (SelectedMode == 0)
            {
                direPath = _path.GetAdminDocumentLandownerDocDire(SelectedWork.FormattedWorkId, SelectedLandowner.FormattedLandownerId,
                    SelectedDocument.DocumentDireName);
            }
            else if (SelectedMode == 2)
            {
                direPath = _path.GetDocumentLandownerDocDire(SelectedWork.FormattedWorkId, SelectedLandowner.FormattedLandownerId,
                    SelectedDocument.DocumentDireName);
            }
            else
            {
                Debug.WriteLine($"[ERROR] SelectedModeが不正のため項目一覧を表示できません。SelectedMode : {SelectedMode}");
                return;
            }

            var vm = new FileManagementViewModel(_nav, _dia, SelectedMode, SelectedDocument.SidebarLabelText, Title, direPath);
            _nav.Navigate(vm);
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
        /// 管理資料の資料ファイルを表示中の場合は遷移しない。
        /// </summary>
        [RelayCommand]
        private void GoToAdminDocumentSettings()
        {
            if (SelectedMode == 0) { return; }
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
        /// 各種資料の資料ファイルを表示中の場合は遷移しない。
        /// </summary>
        [RelayCommand]
        private void GoToDocumentMenuSettings()
        {
            if (SelectedMode == 2) { return; }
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
