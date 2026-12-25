using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Views;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Services;
using WpfApp.Shell.Models;
using WpfApp.Shell.Views.Header;
using WpfApp.Shell.Views.Sidebar;

namespace WpfApp.Screens.Admin.ViewModels
{
    public partial class WorkManagementViewModel : ObservableObject, IShellLayout
    {
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IMessageDialogService _message;
        private readonly IAppPathService _path;
        private readonly IFileService _file;
        private readonly IWorkRepository _workRepos;

        public Type HeaderType => typeof(HeaderType004View);
        public Type SidebarType => typeof(SidebarType003View);

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private int selectedMode = 3;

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

        public WorkManagementViewModel(NavigationService navigationService, IDialogService dialogService,
            IWorkRepository workRepository)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _workRepos = workRepository ?? throw new ArgumentNullException(nameof(workRepository));
            _message = new MessageDialogService();
            _path = new AppPathService();
            _file = new FileService();

            Title = "事業情報管理";
            LoadWorks();
        }

        private async void LoadWorks()
        {
            var list = await _workRepos.GetAllAsync();
            Works = new ObservableCollection<WorkData>(list);
        }

        [RelayCommand]
        private async Task InsertWork()
        {
            // 新規登録用のモデルを作成する
            var work = new WorkData();

            // 新規登録画面を開く
            var vm = new WorkEditViewModel(work, true);
            var window = new WorkEditWindow(vm);

            if (window.ShowDialog() == true)
            {
                // 新規登録画面から入力データを取得する
                var editedWork = vm.Work;

                if (editedWork == null)
                {
                    _message.ShowMessage("事業情報を登録できません。");
                    return;
                }
                // 識別用Guidを設定する
                editedWork.WorkGuid = Guid.NewGuid().ToString();
                // 作成日時、更新日時を設定する
                var now = DateTime.Now;
                editedWork.CreatedAt = now;
                editedWork.UpdatedAt = now;

                try
                {
                    // レコードを登録する
                    var workId = await _workRepos.InsertAndGetWorkIdAsync(editedWork);
                    // 自動採番された事業IDを設定する
                    editedWork.WorkId = workId;
                    // 一覧を更新する
                    Works.Add(editedWork);
                    SelectedWork = editedWork;
                    _message.ShowMessage("事業情報を登録しました。");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("事業情報を登録できませんでした。");
                    Debug.WriteLine($"[ERROR] 事業を登録できませんでした。WorkId：{editedWork.WorkId}");
                    Debug.WriteLine(ex);
                    throw;
                }
            }
        }

        [RelayCommand]
        private async Task UpdateWork()
        {
            if (SelectedWork == null) { return; }

            // 編集用のモデルを作成する
            var work = new WorkData()
            {
                WorkId = SelectedWork.WorkId,
                WorkGuid = SelectedWork.WorkGuid,
                WorkName = SelectedWork.WorkName,
                CreatedAt = SelectedWork.CreatedAt,
                UpdatedAt = SelectedWork.UpdatedAt
            };

            // 編集画面を開く
            var vm = new WorkEditViewModel(work, false);
            var window = new WorkEditWindow(vm);

            if (window.ShowDialog() == true)
            {
                // 編集画面から入力データを取得する
                var editedWork = vm.Work;

                if (editedWork == null)
                {
                    _message.ShowMessage("事業情報を更新できません。");
                    return;
                }

                // 更新日時を設定する
                editedWork.UpdatedAt = DateTime.Now;

                try
                {
                    // レコードを更新する
                    await _workRepos.UpdateAsync(editedWork);
                    // 一覧を更新する
                    var target = Works.FirstOrDefault(x => x.WorkId == editedWork.WorkId);
                    if (target == null)
                    {
                        LoadWorks();
                        SelectedWork = Works.FirstOrDefault(x => x.WorkId == editedWork.WorkId);
                    }
                    else
                    {
                        target.WorkName = editedWork.WorkName;
                        target.UpdatedAt = editedWork.UpdatedAt;
                    }
                    _message.ShowMessage("事業情報を更新しました。");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("事業情報を更新できませんでした。");
                    Debug.WriteLine($"[ERROR] 事業を更新できませんでした。WorkId：{editedWork.WorkId}");
                    Debug.WriteLine(ex);
                    throw;
                }
            }
        }

        [RelayCommand]
        private async Task DeleteWork()
        {
            if (SelectedWork == null) { return; }

            var workId = SelectedWork.WorkId;

            if (_message.ShowConfirm("各種資料や管理資料も削除されます。\nよろしいですか？"))
            {
                // 削除対象ディレクトリリスト
                var direPathList = new List<string>();

                try
                {
                    // 各種資料（対象事業IDディレクトリ）
                    direPathList.Add(_path.GetDocumentWorkDire(SelectedWork.FormattedWorkId));
                    // 管理資料（対象事業IDディレクトリ）
                    direPathList.Add(_path.GetAdminDocumentWorkDire(SelectedWork.FormattedWorkId));

                    foreach (var direPath in direPathList)
                    {
                        // ディレクトリを削除
                        if (Directory.Exists(direPath))
                        {
                            _file.DeleteDirectory(direPath);
                        }
                    }
                }
                catch (IOException ex)
                {
                    _message.ShowMessage("対象のファイルを削除できませんでした。");
                    Debug.WriteLine($"[ERROR] 対象のファイルを削除できませんでした。");
                    Debug.WriteLine(ex);
                    throw;
                }
                catch (UnauthorizedAccessException ex)
                {
                    _message.ShowMessage("削除対象のファイルにアクセス権限がありません。");
                    Debug.WriteLine($"[ERROR] 削除対象のディレクトリやファイルにアクセス権限がありません。");
                    Debug.WriteLine(ex);
                    throw;
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("ファイルの削除時に予期せぬエラーが発生しました。");
                    Debug.WriteLine($"[ERROR] ファイルの削除時に予期せぬエラーが発生しました。");
                    Debug.WriteLine(ex);
                    throw;
                }

                try
                {
                    // レコードを削除する（事業と地権者の紐付けレコードは自動削除される）
                    await _workRepos.DeleteAsync(workId);
                    // 一覧を更新する
                    Works.Remove(SelectedWork);
                    SelectedWork = null;
                    _message.ShowMessage("事業情報を削除しました。");
                }
                catch (Exception ex)
                {
                    _message.ShowMessage("事業情報を削除できませんでした。\n※資料の削除は完了しました。");
                    Debug.WriteLine($"[ERROR] 事業をDBから削除できませんでした。WorkId：{workId}");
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
        /// 事業情報管理画面に留まる。（バインドエラー防止用）
        /// </summary>
        [RelayCommand]
        private void GoToWorkManagement()
        {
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
            var vm = new WorkLandownerManagementViewModel(_nav, _dia, _workRepos, App.WorkLandownerRepository);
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
