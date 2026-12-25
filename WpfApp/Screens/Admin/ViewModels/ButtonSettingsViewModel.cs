using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Enums;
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
    /// ButtonSettingsView.xamlに対応するViewModel。
    /// ボタンの名称設定画面での処理を行う。
    /// </summary>
    public partial class ButtonSettingsViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IButtonRepository _buttonRepos;
        private readonly IMessageDialogService _message;
        private readonly ButtonTypeCategory _category;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 100;

        /// <summary>
        /// 一覧表示用ボタン種別リスト
        /// </summary>
        [ObservableProperty]
        private List<ButtonTypeData> buttonTypes = new();

        /// <summary>
        /// 選択中のボタン種別（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private ButtonTypeData? selectedButtonType;

        /// <summary>
        /// 一覧表示用ボタンデータリスト
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ButtonData> buttons = new();

        /// <summary>
        /// 選択中のボタンデータ（nullの場合は未選択状態を表す）
        /// </summary>
        [ObservableProperty]
        private ButtonData? selectedButton;

        public ButtonSettingsViewModel(NavigationService navigationService, IDialogService dialogService,
            IButtonRepository buttonRepository, int selectedMode, ButtonTypeCategory category)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _buttonRepos = buttonRepository ?? throw new ArgumentNullException(nameof(buttonRepository));
            _message = new MessageDialogService();

            SelectedMode = selectedMode;
            Title = GetButtonTypeName() + "ボタンの名称設定";
            _category = category;
            SetButtonTypes();
        }

        private string GetButtonTypeName()
        {
            return SelectedMode switch
            {
                0 => $"管理資料 - ",
                1 => $"補償のあらまし - ",
                2 => $"各種資料 - ",
                _ => ""
            };
        }

        private void SetButtonTypes()
        {
            ButtonTypes.Clear();

            if (_category == ButtonTypeCategory.Aramashi)
            {
                ButtonTypes.Add(createButtonTypeData(1, "用地補償の手順"));
                ButtonTypes.Add(createButtonTypeData(2, "その他"));
            }
            else if (_category == ButtonTypeCategory.Document)
            {
                ButtonTypes.Add(createButtonTypeData(3, "事業全般資料"));
                ButtonTypes.Add(createButtonTypeData(4, "地権者個別資料"));
            }
            else if (_category == ButtonTypeCategory.AdminDocument)
            {
                ButtonTypes.Add(createButtonTypeData(5, "事業全般管理資料"));
                ButtonTypes.Add(createButtonTypeData(6, "地権者個別管理資料"));
            }
        }

        private ButtonTypeData createButtonTypeData(int type, string typeName)
        {
            return new ButtonTypeData()
            {
                Type = type,
                TypeName = typeName
            };
        }

        partial void OnSelectedButtonTypeChanged(ButtonTypeData? value)
        {
            LoadButtons();
        }

        private async void LoadButtons()
        {
            if (SelectedButtonType == null) { return; }

            var list = await _buttonRepos.GetButtonsAsync(SelectedButtonType.Type);
            Buttons = new ObservableCollection<ButtonData>(list);
            SelectedButton = null;
        }

        /// <summary>
        /// 選択中のボタンのコンテント文字列をボタンの名称編集画面に渡す。
        /// ボタンの名称編集画面から返ってきた入力値を登録する。
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task EditButton()
        {
            if(SelectedButtonType == null) { return; }
            if (SelectedButton == null) { return; }

            // 更新用データを作成する
            var editedButton = SelectedButton;

            // ボタンの名称編集画面を開く
            var vm = new ButtonEditViewModel(editedButton.Content, _category);
            var window = new ButtonEditWindow(vm, SelectedButtonType.Type);

            if (window.ShowDialog() == true)
            {
                // ボタンの名称編集画面から入力データを取得する
                var editedContent = vm.Content;

                if (string.IsNullOrWhiteSpace(editedContent))
                {
                    _message.ShowMessage("ボタンの名称を変更できません。");
                    Debug.WriteLine($"[ERROR] ボタンの名称を変更できません。Type: {editedButton.Type}, Id：{editedButton.Id}");
                    return;
                }
                // 入力データを設定する
                editedButton.Content = editedContent;
                // 更新日時を設定する
                editedButton.UpdatedAt = DateTime.Now;

                try
                {
                    // レコードを更新する
                    await _buttonRepos.UpdateAsync(editedButton);
                    // 一覧を更新する
                    var target = Buttons.FirstOrDefault(x => x.Id == editedButton.Id);
                    if (target == null)
                    {
                        LoadButtons();
                        SelectedButton = Buttons.FirstOrDefault(x => x.Id == editedButton.Id);
                    }
                    else
                    {
                        target.Content = editedButton.Content;
                        target.UpdatedAt = editedButton.UpdatedAt;
                    }
                    _message.ShowMessage("ボタンの名称を変更しました。");
                    Debug.WriteLine($"[DEBUG] ボタンの名称を変更しました。Type: {editedButton.Type}, Id：{editedButton.Id}");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("ボタンの名称を変更できませんでした。");
                    Debug.WriteLine($"[ERROR] ボタンの名称を変更できませんでした。Type: {editedButton.Type}, Id：{editedButton.Id}");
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
        /// 管理資料のボタンを表示中の場合は遷移しない。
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
        /// 補償のあらましのボタンを表示中の場合は遷移しない。
        /// </summary>
        [RelayCommand]
        private void GoToAramashiMenuSettings()
        {
            if (SelectedMode == 1) { return; }
            var vm = new AramashiMenuSettingsViewModel(_nav, _dia);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 各種資料設定画面に遷移する。
        /// 各種資料のボタンを表示中の場合は遷移しない。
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
