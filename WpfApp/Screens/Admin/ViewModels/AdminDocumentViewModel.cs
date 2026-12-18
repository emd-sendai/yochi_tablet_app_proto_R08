using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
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
    /// <summary>
    /// AdminDocumentView.xamlに対応するViewModel。
    /// 管理資料画面での処理を行う。
    /// </summary>
    public partial class AdminDocumentViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IFileService _file;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IWorkRepository _workRepos;
        private readonly IWorkLandownerRepository _workLandownerRepos;
        private readonly IButtonRepository _buttonRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 0;

        /// <summary>
        /// ボタンの名称表示用ボタンデータリスト（事業全般管理資料）
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ButtonData> workButtons = new();

        /// <summary>
        /// ボタンの名称表示用ボタンデータリスト（地権者個別管理資料）
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ButtonData> landownerButtons = new();

        /// <summary>
        /// 事業リスト
        /// </summary>
        [ObservableProperty]
        private List<WorkData> works = new();

        /// <summary>
        /// 選択中の事業（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private WorkData? selectedWork;

        /// <summary>
        /// 事業に紐付けられた地権者リスト
        /// </summary>
        [ObservableProperty]
        private List<LandownerData> workLandowners = new();

        /// <summary>
        /// 選択中の地権者（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private LandownerData? selectedLandowner;

        public AdminDocumentViewModel(NavigationService navigationService, IDialogService dialogService,
            IWorkRepository workRepository, IWorkLandownerRepository workLandownerRepository,
            IButtonRepository buttonRepository)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _workRepos = workRepository ?? throw new ArgumentNullException(nameof(workRepository));
            _workLandownerRepos = workLandownerRepository ?? throw new ArgumentNullException(nameof(workLandownerRepository));
            _buttonRepos = buttonRepository ?? throw new ArgumentNullException(nameof(buttonRepository));
            _file = new FileService();
            _message = new MessageDialogService();
            _path = new AppPathService();

            Title = "管理資料（準備中）";

            LoadWorkButtons();
            LoadLandownerButtons();
            LoadWorks();
        }

        private async void LoadWorkButtons()
        {
            var list = await _buttonRepos.GetButtonsAsync(5);
            WorkButtons = new ObservableCollection<ButtonData>(list);
        }

        private async void LoadLandownerButtons()
        {
            var list = await _buttonRepos.GetButtonsAsync(6);
            LandownerButtons = new ObservableCollection<ButtonData>(list);
        }

        private async void LoadWorks()
        {
            Works = await _workRepos.GetAllAsync();
        }

        partial void OnSelectedWorkChanged(WorkData? oldValue, WorkData? newValue)
        {
            // 選択中の事業が変更され、変更後の値がnullではない場合
            if (oldValue != newValue && newValue != null)
            {
                LoadWorkLandowners(newValue.WorkId);
            }
        }

        private async void LoadWorkLandowners(int workId)
        {
            WorkLandowners = await _workLandownerRepos.GetLandownersByWorkIdAsync(workId);
            SelectedLandowner = null;
        }

        /// <summary>
        /// 準備中ダイアログを表示する。（機能作成後削除）
        /// </summary>
        private void ShowTestMessage()
        {
            // 準備中ダイアログを表示する
            _message.ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument01()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument02()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument03()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument04()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument05()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument06()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument07()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenWorkDocument08()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument01()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument02()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument03()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument04()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument05()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument06()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument07()
        {
            ShowTestMessage();
        }

        [RelayCommand]
        private void OpenLandownerDocument08()
        {
            ShowTestMessage();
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
        private void GoToAdminMenu()
        {
            var vm = new AdminMenuViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 管理資料画面に留まる。（バインドエラー防止用）
        /// </summary>
        [RelayCommand]
        private void GoToAdminDocument()
        {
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
