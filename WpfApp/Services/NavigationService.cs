using System.Windows.Controls;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.ViewModels;
using WpfApp.Screens.Admin.Views;
using WpfApp.Screens.Aramashi.Models;
using WpfApp.Screens.Aramashi.ViewModels;
using WpfApp.Screens.Aramashi.Views;
using WpfApp.Screens.Documents.ViewModels;
using WpfApp.Screens.Documents.Views;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Screens.Menu.Views;
using WpfApp.Shell.Models;
using WpfApp.Shell.ViewModels;

namespace WpfApp.Services
{
    /// <summary>
    /// 画面遷移処理を行うサービスクラス。
    /// </summary>
    public class NavigationService
    {
        private readonly ContentControl _contentControl;
        private readonly ShellViewModel _shellViewModel;
        private readonly Stack<object> _history = new();
        private readonly Stack<PresentationPageState> _presentationPageStates = new(); 

        public NavigationService(ContentControl contentControl , ShellViewModel shellViewModel)
        {
            _contentControl = contentControl;
            _shellViewModel = shellViewModel;
        }

        /// <summary>
        /// 引数のViewModelをもとに対応する画面へ遷移する。
        /// 表示中の画面は遷移前に_historyに記録される。
        /// </summary>
        /// <param name="viewModel"></param>
        /// <exception cref="ArgumentException">
        /// ViewModelが存在しない場合。
        /// </exception>
        public void Navigate(object viewModel)
        {
            if (viewModel is not IShellLayout layout)
            {
                throw new ArgumentNullException("IShellLayoutを実装していないViewModelです。", nameof(viewModel));
            }

            if (_contentControl.Content is UserControl currentView &&
                currentView.DataContext != null)
            {
                // _historyに記録する
                _history.Push(currentView.DataContext);

                // PresentationViewerViewModelから別のViewModelを表示する場合
                if (currentView.DataContext is PresentationViewerViewModel
                    && viewModel is not PresentationViewerViewModel )
                {
                    // リンクテキストからの遷移記録を初期化する
                    _presentationPageStates.Clear();
                }

                // MenuViewModelからAdminMenuViewModelを表示する場合
                if (currentView.DataContext is MenuViewModel && viewModel is AdminMenuViewModel)
                {
                    // _historyを初期化する
                    _history.Clear();
                }

                // メイン機能以外（管理機能）からメインメニューを表示する場合
                if (currentView.DataContext is not AramashiMenuViewModel && currentView.DataContext is not PresentationViewerViewModel
                    && currentView.DataContext is not DocumentMenuViewModel && viewModel is MenuViewModel)
                {
                    // _historyを初期化する
                    _history.Clear();
                }

                // 表示を切り替える
                ShowView(currentView.DataContext, viewModel);
            }
            else
            {
                // 表示を切り替える
                ShowView(viewModel);
            }

        }

        public void PushPresentationPageStates(PresentationCategory category, int index)
        {
            // ページの状態を記録
            _presentationPageStates.Push(new PresentationPageState
            {
                Category = category,
                Index = index
            });
        }

        public PresentationPageState? PopPresentationPageState()
        {
            if (_presentationPageStates.Count == 0)
            {
                return null;
            }

            return _presentationPageStates.Pop();
        }

        public int GetPresentationPageStatesCount()
        {
            return _presentationPageStates.Count;
        }

        /// <summary>
        /// １つ前に表示していた画面に遷移する。
        /// 遷移対象が指定されている場合はその画面に遷移する。
        /// </summary>
        public void GoBack()
        {
            if (_contentControl.Content is UserControl currentView)
            {
                if (currentView.DataContext is INavigationTarget nav && nav.CreateBackViewModel != null)
                {
                    // 指定の画面に遷移する
                    var backViewModel = nav.CreateBackViewModel();
                    ShowView(currentView.DataContext, backViewModel);
                    return;
                }
                // _historyの記録が1つ前の画面に遷移する
                GoBackFromHistory(currentView.DataContext);
            }
        }

        private void GoBackFromHistory(object viewModel)
        {
            if (_history.Count == 0)
            {
                return;
            }
            var previousVm = _history.Pop();
            ShowView(viewModel, previousVm);
        }

        private UserControl GetView(object viewModel)
        {
            return viewModel switch
            {
                /* メインメニュー */
                MenuViewModel => new MenuView(),
                // 補償のあらまし
                AramashiMenuViewModel => new AramashiMenuView(),
                PresentationViewerViewModel => new PresentationViewerView(),
                // 各種資料
                DocumentMenuViewModel => new DocumentMenuView(),

                /* 管理メニュー */
                AdminMainMenuViewModel => new AdminMainMenuView(),
                // 管理資料
                AdminDocumentViewModel => new AdminDocumentView(),
                // アプリ全般設定
                AdminMenuViewModel => new AdminMenuView(),

                // 管理資料設定
                AdminDocumentSettingsViewModel => new AdminDocumentSettingsView(),

                // 補償のあらまし設定
                AramashiMenuSettingsViewModel => new AramashiMenuSettingsView(),
                // 補償のあらまし設定 - パンフレットファイル設定
                AramashiDocumentManagementViewModel => new AramashiDocumentManagementView(),
                // 補償のあらまし設定 - 動画設定
                VideoSettingsViewModel => new VideoSettingsView(),
                // 補償のあらまし設定 - 動画設定 - 動画ファイル
                VideoFileSettingsViewModel => new VideoFileSettingsView(),
                // 補償のあらまし設定 - 動画設定 - 動画チャプター（統合版動画）
                VideoChapterSettingsViewModel => new VideoChapterSettingsView(),

                // 各種資料設定
                DocumentMenuSettingsViewModel => new DocumentMenuSettingsView(),
                // 各種資料設定 - 資料ファイル設定
                DocumentManagementViewModel => new DocumentManagementView(),
                // 各種資料設定 - 資料ファイル設定 - 事業全般資料
                WorkDocumentManagementViewModel => new WorkDocumentManagementView(),
                // 各種資料設定 - 資料ファイル設定 - 地権者個別資料
                LandownerDocumentManagementViewModel => new LandownerDocumentManagementView(),

                // 共通画面（補償のあらまし設定、各種資料設定）
                // ボタンの名称設定画面
                ButtonSettingsViewModel => new ButtonSettingsView(),
                // ファイル管理画面
                FileManagementViewModel => new FileManagementView(),

                // 事業情報管理
                WorkManagementViewModel => new WorkManagementView(),

                // 地権者情報管理
                LandownerManagementViewModel => new LandownerManagementView(),

                // 事業実績管理
                WorkLandownerManagementViewModel => new WorkLandownerManagementView(),

                // 管理者パスワード
                AdminPasswordSettingsViewModel => new AdminPasswordSettingsView(),

                // 資料一覧出力
                DocumentListViewModel => new DocumentListView(),

                // データ初期化
                DataInitializationViewModel => new DataInitializationView(),

                _ => throw new ArgumentException("Unknown ViewModel"),
            };
        }

        private void ShowView(object viewModel)
        {
            if (viewModel is not IShellLayout layout)
            {
                throw new ArgumentNullException("IShellLayoutを実装していないViewModelです。", nameof(viewModel));
            }

            UserControl view = GetView(viewModel);

            view.DataContext = viewModel;
            // ヘッダー、サイドバーを更新
            _shellViewModel.UpdateLayout(viewModel, layout);
            // メインを更新
            _contentControl.Content = view;
        }

        private void ShowView(object currentVm, object newVm)
        {
            if (newVm is not IShellLayout newLayout)
            {
                throw new ArgumentNullException("IShellLayoutを実装していないViewModelです。", nameof(newVm));
            }

            if (currentVm is WorkDocumentManagementViewModel wdmVm)
            {
                if (newVm is DocumentManagementViewModel dmVm)
                {
                    dmVm.SelectedWork = wdmVm.SelectedWork;
                    newVm = dmVm;
                }
            }
            else if (currentVm is LandownerDocumentManagementViewModel ldmVm)
            {
                if (newVm is DocumentManagementViewModel dmVm)
                {
                    dmVm.SelectedWork = ldmVm.SelectedWork;
                    newVm = dmVm;
                }
            }

            UserControl view = GetView(newVm);

            view.DataContext = newVm;
            // ヘッダー、サイドバーを更新
            _shellViewModel.UpdateLayout(newVm, newLayout);
            // メインを更新
            _contentControl.Content = view;
        }
    }
}
