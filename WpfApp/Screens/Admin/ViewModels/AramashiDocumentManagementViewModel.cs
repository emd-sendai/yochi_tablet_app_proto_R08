using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Enums;
using WpfApp.Screens.Admin.Models;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Services;
using WpfApp.Shell.Models;
using WpfApp.Shell.Views.Header;
using WpfApp.Shell.Views.Sidebar;

namespace WpfApp.Screens.Admin.ViewModels
{
    public partial class AramashiDocumentManagementViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IButtonRepository _buttonRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 1;

        /// <summary>
        /// 補償のあらまし区分一覧
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<AramashiCategoryData> categories = new();

        /// <summary>
        /// 選択中のあらまし区分（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private AramashiCategoryData? selectedCategory;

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

        public AramashiDocumentManagementViewModel(NavigationService navigationService, IDialogService dialogService,
            IButtonRepository buttonRepository)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _buttonRepos = buttonRepository ?? throw new ArgumentNullException(nameof(buttonRepository));
            _message = new MessageDialogService();
            _path = new AppPathService();

            Title = "補償のあらまし - パンフレットファイル設定";
            SetCategories();
        }

        private void SetCategories()
        {
            Categories.Clear();
            Categories.Add(CreateAramashiCategoryData(AramashiCategory.Requests, "権利者の皆さまにお願いしたいこと"));
            Categories.Add(CreateAramashiCategoryData(AramashiCategory.Aramashi, "用地補償の手順"));
            Categories.Add(CreateAramashiCategoryData(AramashiCategory.Others, "その他"));
        }

        private AramashiCategoryData CreateAramashiCategoryData(AramashiCategory category, string categoryName)
        {
            return new AramashiCategoryData()
            {
                Category = category,
                CategoryName = categoryName
            };
        }

        partial void OnSelectedCategoryChanged(AramashiCategoryData? value)
        {
            if (value == null) { return; }

            if (value.Category == AramashiCategory.Requests)
            {
                SetRequestsButton();
            }
            else if (value.Category == AramashiCategory.Aramashi)
            {
                SetAramashiButton();
            }
            else if (value.Category == AramashiCategory.Others)
            {
                LoadOthersButtons();
            }
        }

        private void SetRequestsButton()
        {
            var button = new ButtonData()
            {
                Type = 0,
                Id = 0,
                Content = "権利者の皆さまにお願いしたいこと"
            };
            Documents.Clear();
            Documents.Add(button);
            SelectedDocument = null;
        }

        private void SetAramashiButton()
        {
            var button = new ButtonData()
            {
                Type = 0,
                Id = 0,
                Content = "用地補償の手順"
            };
            Documents.Clear();
            Documents.Add(button);
            SelectedDocument = null;
        }

        private async void LoadOthersButtons()
        {
            var list = await _buttonRepos.GetButtonsAsync(2);
            Documents = new ObservableCollection<ButtonData>(list);
            SelectedDocument = null;
        }

        [RelayCommand]
        private void Select()
        {
            if (SelectedCategory == null) { return; }
            if (SelectedDocument == null) { return; }

            var direPath = string.Empty;
            if (SelectedCategory.Category == AramashiCategory.Requests)
            {
                direPath = _path.RequestsDocumentDire;
            }
            else if (SelectedCategory.Category == AramashiCategory.Aramashi)
            {
                direPath = _path.AramashiDocumentDire;
            }
            else if (SelectedCategory.Category == AramashiCategory.Others)
            {
                direPath = _path.GetOthersDocumentDire(SelectedDocument.FormattedId);
            }
            else
            {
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
