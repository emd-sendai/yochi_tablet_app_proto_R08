using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Common.ViewModels;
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

        public Type HeaderType => typeof(HeaderType001View);
        public Type SidebarType => typeof(SidebarType004View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 102;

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

            Title = "管理資料";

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
        /// 事業全般管理資料の各項目に対応する資料選択画面を表示する。
        /// </summary>
        /// <param name="buttonId"></param>
        private void OpenWorkDocument(int buttonId)
        {
            if (SelectedWork == null) { return; }

            var targetButton = WorkButtons.FirstOrDefault(x => x.Id == buttonId);
            if (targetButton == null) { return; }

            var folderName = targetButton.DocumentDireName;

            if (string.IsNullOrWhiteSpace(folderName)) { return; }

            var direPath = _path.GetAdminDocumentWorkDocDire(SelectedWork.FormattedWorkId, folderName);
            var list = _file.GetFiles(direPath);

            // 資料が存在しない場合
            if (list.Count <= 0)
            {
                Debug.WriteLine($"[DEBUG] ファイルが存在しません {direPath}");
                //メッセージウィンドウを表示
                _message.ShowMessage("ファイルが存在しません。");
            }
            else
            {
                // 非モーダル表示
                _dia.ShowWindow<DocumentSelectViewModel>(list);
            }
        }

        [RelayCommand]
        private void OpenWorkDocument01()
        {
            OpenWorkDocument(1);
        }

        [RelayCommand]
        private void OpenWorkDocument02()
        {
            OpenWorkDocument(2);
        }

        [RelayCommand]
        private void OpenWorkDocument03()
        {
            OpenWorkDocument(3);
        }

        [RelayCommand]
        private void OpenWorkDocument04()
        {
            OpenWorkDocument(4);
        }

        [RelayCommand]
        private void OpenWorkDocument05()
        {
            OpenWorkDocument(5);
        }

        [RelayCommand]
        private void OpenWorkDocument06()
        {
            OpenWorkDocument(6);
        }

        [RelayCommand]
        private void OpenWorkDocument07()
        {
            OpenWorkDocument(7);
        }

        [RelayCommand]
        private void OpenWorkDocument08()
        {
            OpenWorkDocument(8);
        }

        /// <summary>
        /// 地権者個別管理資料の各項目に対応する資料選択画面を表示する。
        /// </summary>
        /// <param name="buttonId"></param>
        private void OpenLandownerDocument(int buttonId)
        {
            if (SelectedWork == null) { return; }
            if (SelectedLandowner == null) { return; }

            var targetButton = LandownerButtons.FirstOrDefault(x => x.Id == buttonId);
            if (targetButton == null) { return; }

            var folderName = targetButton.DocumentDireName;

            if (string.IsNullOrWhiteSpace(folderName)) { return; }

            var direPath = _path.GetAdminDocumentLandownerDocDire(SelectedWork.FormattedWorkId,
                SelectedLandowner.FormattedLandownerId, folderName);
            var list = _file.GetFiles(direPath);

            // 資料が存在しない場合
            if (list.Count <= 0)
            {
                Debug.WriteLine($"[DEBUG] ファイルが存在しません {direPath}");
                //メッセージウィンドウを表示
                _message.ShowMessage("ファイルが存在しません。");
            }
            else
            {
                // 非モーダル表示
                _dia.ShowWindow<DocumentSelectViewModel>(list);
            }
        }

        [RelayCommand]
        private void OpenLandownerDocument01()
        {
            OpenLandownerDocument(1);
        }

        [RelayCommand]
        private void OpenLandownerDocument02()
        {
            OpenLandownerDocument(2);
        }

        [RelayCommand]
        private void OpenLandownerDocument03()
        {
            OpenLandownerDocument(3);
        }

        [RelayCommand]
        private void OpenLandownerDocument04()
        {
            OpenLandownerDocument(4);
        }

        [RelayCommand]
        private void OpenLandownerDocument05()
        {
            OpenLandownerDocument(5);
        }

        [RelayCommand]
        private void OpenLandownerDocument06()
        {
            OpenLandownerDocument(6);
        }

        [RelayCommand]
        private void OpenLandownerDocument07()
        {
            OpenLandownerDocument(7);
        }

        [RelayCommand]
        private void OpenLandownerDocument08()
        {
            OpenLandownerDocument(8);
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
        /// 管理資料画面に留まる。（バインドエラー防止用）
        /// </summary>
        [RelayCommand]
        private void GoToAdminDocument()
        {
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
    }
}
