using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using WpfApp.Common.Models;
using WpfApp.Common.ViewModels;
using WpfApp.Common.Views;
using WpfApp.Interfaces;
using WpfApp.Screens.Aramashi.Models;
using WpfApp.Screens.Documents.ViewModels;
using WpfApp.Screens.Menu.ViewModels;
using WpfApp.Services;
using WpfApp.Shell.Models;
using WpfApp.Shell.Views.Header;
using WpfApp.Shell.Views.Sidebar;

namespace WpfApp.Screens.Aramashi.ViewModels
{
    /// <summary>
    /// PresentationViewerView.xamlに対応するViewModel。
    /// プレゼンテーション表示画面での処理を行う。
    /// </summary>
    public partial class PresentationViewerViewModel : ObservableObject, IShellLayout
    {
        public int _index = 0;
        private readonly NavigationService _nav;
        private readonly IDialogService _dia;
        private readonly IFileService _file;
        private readonly IMessageDialogService _messageDialog;
        private readonly IAppPathService _path;
        private readonly IVideoService _video;

        public Type HeaderType => typeof(HeaderType002View);
        public Type SidebarType => typeof(SidebarType002View);

        [ObservableProperty]
        private int selectedMode = 0;

        [ObservableProperty]
        private string title;

        /// <summary>
        /// ボタンの名称表示用ボタンデータリスト（用地補償の手順）
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Common.Models.ButtonData> aramashiButtons;

        /// <summary>
        /// ボタンの名称表示用ボタンデータリスト（その他）
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Common.Models.ButtonData> othersButtons;

        /// <summary>
        /// 表示用ページデータリスト
        /// </summary>
        public ObservableCollection<PresentationPageConfig> Slides { get; } = new();

        /// <summary>
        /// 表示中のページデータ
        /// </summary>
        [ObservableProperty]
        private PresentationPageConfig? currentSlide;

        /// <summary>
        /// ページのチェックボックスの状態保持用ディクショナリ
        /// </summary>
        [ObservableProperty]
        private Dictionary<string, bool> pageCheckStates = new();

        /// <summary>
        /// 本手順/本項目TOPボタン用ラベル
        /// </summary>
        [ObservableProperty]
        private string? topButtonText;

        [ObservableProperty]
        private bool canGoBackToLink = false;

        /// <summary>
        /// 用地補償の手順の番号をキー、各手順の最初のページを値として保持する。
        /// </summary>
        private Dictionary<int, int> SectionPageCounts = new();

        public bool AllPagesChecked => PageCheckStates.Count > 0 && PageCheckStates.All(kv => kv.Value);
        
        public bool CanGoPrev => _index > 0;
        public bool CanGoNext => _index < Slides.Count - 1;

        /// <summary>
        /// 表示倍率
        /// </summary>
        [ObservableProperty]
        private double scale = 1.0;

        public double MinScale { get; } = 0.1;
        public double MaxScale { get; } = 5.0;

        private List<string> _jsonPathList;

        public readonly PresentationCategory _category;

        public PresentationViewerViewModel(NavigationService navigationService, IDialogService dialogService, 
            PresentationCategory category, ObservableCollection<Common.Models.ButtonData> aramashiButtonList, 
            ObservableCollection<Common.Models.ButtonData> othersButtonList)
        {
            _nav = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dia = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _file = new FileService();
            _messageDialog = new MessageDialogService();
            _path = new AppPathService();
            _video = new VideoService();

            AramashiButtons = aramashiButtonList;
            OthersButtons = othersButtonList;

            // カテゴリを設定する
            _category = category;

            if (_category == PresentationCategory.Aramashi)
            {
                Title = "Ⅰ 用地補償の手順";
            }
            else
            {
                Title = string.Empty;
            }

            // 表示するページのデータが格納されたJSONファイルのパスリストを取得する
            _jsonPathList = GetJsonPaths();

            if (_jsonPathList.Count > 0)
            {
                var slideList = LoadSlidesFromJsons(_jsonPathList);

                if (slideList != null && slideList.Count > 0)
                {
                    Slides.Clear();
                    foreach (var slide in slideList)
                    {
                        Slides.Add(slide);
                    }
                }
                else
                {
                    Debug.WriteLine($"[DEBUG] スライドデータを取得できません");
                    _messageDialog.ShowMessage("スライドデータを取得できません");
                    return;
                }

                CurrentSlide = Slides.Count > 0 ? Slides[0] : null;
            }
            else
            {
                Debug.WriteLine($"[DEBUG] スライドデータを取得できません");
                _messageDialog.ShowMessage("スライドデータを取得できません");
                return;
            }

            // 本手順/本項目TOPボタン用ラベルを設定する
            TopButtonText = GetTopButtonText();

            // リンク元に戻るボタンの表示状態を設定する
            if (_nav.GetPresentationPageStatesCount() > 0)
            {
                CanGoBackToLink = true;
            }
        }

        /// <summary>
        /// 補償のあらましのカテゴリに応じたJSONファイルパスリストを取得する。
        /// </summary>
        /// <returns></returns>
        private List<string> GetJsonPaths()
        {
            List<string> pathList = new();

            switch (_category)
            {
                case PresentationCategory.Aramashi:

                    for (int i = 1; ; i++)
                    {
                        var aramashiPath = _path.GetAramashiSlidePath(i);
                        if (!Path.Exists(aramashiPath)) break;

                        pathList.Add(aramashiPath);
                        Debug.WriteLine($"[DEBUG] スライドパスを追加: {aramashiPath}");
                    }
                    break;

                case PresentationCategory.Others001:

                    var others001Path = _path.OthersSlide001Path;
                    pathList.Add(others001Path);
                    Debug.WriteLine($"[DEBUG] スライドパスを追加: {others001Path}");
                    break;

                case PresentationCategory.Others002:

                    var others002Path = _path.OthersSlide002Path;
                    pathList.Add(others002Path);
                    Debug.WriteLine($"[DEBUG] スライドパスを追加: {others002Path}");
                    break;

                case PresentationCategory.Others003:

                    var others003Path = _path.OthersSlide003Path;
                    pathList.Add(others003Path);
                    Debug.WriteLine($"[DEBUG] スライドパスを追加: {others003Path}");
                    break;

                case PresentationCategory.Others004:

                    var others004Path = _path.OthersSlide004Path;
                    pathList.Add(others004Path);
                    Debug.WriteLine($"[DEBUG] スライドパスを追加: {others004Path}");
                    break;
            }
            return pathList;
        }

        /// <summary>
        /// JSONファイルの内容をPresentationPageConfigとして取得する。（表示用）
        /// </summary>
        /// <param name="pathList"></param>
        /// <returns></returns>
        private List<PresentationPageConfig> LoadSlidesFromJsons(List<string> pathList)
        {
            List<PresentationPageConfig> ret = new List<PresentationPageConfig>();

            int globalIndex = 0;
            int slidePartIndex = 1;

            foreach (var path in pathList) 
            {
                var videofolderName = slidePartIndex.ToString("D3");

                if (File.Exists(path))
                {
                    var jsonText = File.ReadAllText(path);
                    var slideList = JsonSerializer.Deserialize<List<PresentationPageConfig>>(jsonText,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (slideList != null)
                    {
                        // スライドを順番に並べ替える
                        slideList = slideList.OrderBy(x => x.OriginalIndex).ToList();

                        string slideDir = Path.GetDirectoryName(path)!;
                        int slideTopPageGlobalIndex = 0;

                        for (int i = 0; i < slideList.Count; i++)
                        {
                            slideList[i].SourceJsonPath = path;     // 元のJSONパス
                            slideList[i].PageIndex = $"{slideList[i].OriginalIndex + 1} / {slideList.Count}";　　// ページ番号表示用
                            slideList[i].GlobalIndex = globalIndex; // 全体での順番
                            slideList[i].ResolvePaths(slideDir);
                            slideList[i].VideoFolderName = videofolderName; // 用地補償の手順スライドでのみ使用(不要になる可能性あり)
                            slideList[i].SectionIndex = slidePartIndex;

                            if (i == 0)
                            {
                                slideTopPageGlobalIndex = globalIndex;
                                // 用地補償の手順の番号をキー、各手順の最初のページを値として辞書に保存
                                SectionPageCounts.Add(slidePartIndex, slideTopPageGlobalIndex);
                            }
                            slideList[i].TopPageGlobalIndex = slideTopPageGlobalIndex;　　// 手順（項目）のTOPページ番号

                            ret.Add(slideList[i]);

                            globalIndex++;
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"[DEBUG] スライドデータが空です: {path}");
                        break;
                    }
                }
                else
                {
                    Debug.WriteLine($"[DEBUG] スライドデータが見つかりません: {path}");
                    break;
                }

                slidePartIndex++;
            }
            return ret;
        }

        /// <summary>
        /// JSONファイルの内容をPresentationPageConfigとして取得する。（保存先データ取得用）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private List<PresentationPageConfig> LoadSlidesFromJson(string path)
        {
            List<PresentationPageConfig> ret = new List<PresentationPageConfig>();

            if (File.Exists(path))
            {
                var jsonText = File.ReadAllText(path);
                var slideList = JsonSerializer.Deserialize<List<PresentationPageConfig>>(jsonText,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (slideList != null)
                {
                    // スライドを順番に並べ替える
                    slideList = slideList.OrderBy(x => x.OriginalIndex).ToList();

                    string slideDir = Path.GetDirectoryName(path)!;

                    for (int i = 0; i < slideList.Count; i++)
                    {
                        slideList[i].SourceJsonPath = path;  // 元のJSONパス
                        slideList[i].ResolvePaths(slideDir);
                        ret.Add(slideList[i]);
                    }
                    return ret;
                }
                else
                {
                    Debug.WriteLine($"[DEBUG] スライドデータが空です: {path}");
                    return ret;
                }
            }
            else
            {
                Debug.WriteLine($"[DEBUG] スライドデータが見つかりません: {path}");
                return ret;
            }
        }

        /// <summary>
        /// 補償のあらましのカテゴリに応じた本手順/本項目TOPボタン用ラベルを取得する
        /// </summary>
        /// <returns></returns>
        private string GetTopButtonText()
        {
            var ret = "本項目TOP";

            if (_category == PresentationCategory.Aramashi)
            {
                ret = "本手順TOP";
            }

            return ret;
        }

        /// <summary>
        /// sectionIndexと一致する用地補償の手順の最初のページ番号を取得する。
        /// 一致する手順番号が存在しない場合は1ページを表示する。
        /// </summary>
        /// <param name="sectionIndex"></param>
        /// <returns></returns>
        private int GetSectionFirstPages(int sectionIndex)
        {
            int firstPage = 0;

            if (SectionPageCounts.TryGetValue(sectionIndex, out int pageCount))
            {
                firstPage = pageCount;
            }

            return firstPage;
        }

        /// <summary>
        /// ページのチェックボックスの状態をJSONファイルに保存する。
        /// </summary>
        /// <param name="slide"></param>
        private void SaveSlidesToJson(PresentationPageConfig slide)
        {
            try
            {
                if(slide != null && File.Exists(slide.SourceJsonPath))
                {
                    List<PresentationPageConfig> saveSlideList = LoadSlidesFromJson(slide.SourceJsonPath);

                    for(int i = 0; i < saveSlideList.Count; i++)
                    {
                        if (saveSlideList[i].OriginalIndex == slide.OriginalIndex)
                        {
                            saveSlideList[i] = slide;
                        }
                    }
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    var json = JsonSerializer.Serialize(saveSlideList, options);
                    File.WriteAllText(slide.SourceJsonPath, json);
                    Debug.WriteLine($"[DEBUG] チェックボックスの情報を保存しました: {slide.SourceJsonPath}");
                }
            }
            catch (Exception ex)
            {
                _messageDialog.ShowMessage($"チェックボックスの情報を保存できません");
                Debug.WriteLine($"[DEBUG] チェックボックスの情報を保存できません: {ex.Message}");
            }
        }

        /// <summary>
        /// サブタイトル横のチェックボックスの状態を更新する。
        /// </summary>
        /// <param name="slideId"></param>
        /// <param name="checkBoxId"></param>
        /// <param name="isChecked"></param>
        public void UpdateCheckBoxState(string slideId, string checkBoxId, bool isChecked)
        {
            PresentationPageConfig? slide = Slides.FirstOrDefault(s => s.Id == slideId);
            if (slide == null) return;

            var section = slide.Sections.FirstOrDefault(sec => sec.CheckBox?.Id == checkBoxId);
            if (section?.CheckBox != null)
            {
                section.CheckBox.IsChecked = isChecked;
                SaveSlidesToJson(slide);
            }

            // CheckBoxの状態が変わるたびにチェックボックスの全チェック判定を更新
            UpdateAllCheckedState(slideId);
        }

        /// <summary>
        /// サブタイトル横のチェックボックスの全チェック判定を更新する。
        /// </summary>
        /// <param name="slideId"></param>
        public void UpdateAllCheckedState(string slideId)
        {
            var slide = Slides.FirstOrDefault(s => s.Id == slideId);
            if (slide == null) return;

            var sections = slide.Sections;
            if (sections == null) return;

            List<CheckBoxData> checkBoxes = new();

            for(int i = 0; i < sections.Count; i++)
            {
                var section = sections[i];
                if (section.CheckBox != null)
                {
                    checkBoxes.Add(section.CheckBox);
                }
            }

            // チェックボックスが存在しない場合は true 扱い
            bool allChecked = checkBoxes.Count == 0 || checkBoxes.All(cb => cb.IsChecked);

            // 辞書に結果を格納（既存なら上書き）
            PageCheckStates[slideId] = allChecked;

            // Dictionary変更通知
            OnPropertyChanged(nameof(PageCheckStates));
            // すべてのPageのCheckBox判定変更通知
            OnPropertyChanged(nameof(AllPagesChecked));
        }

        /// <summary>
        /// デーブル内のチェックボックスの状態を更新する。
        /// </summary>
        /// <param name="slideId"></param>
        /// <param name="data"></param>
        /// <param name="cbData"></param>
        /// <param name="checkBoxId"></param>
        /// <param name="isChecked"></param>
        public void UpdateTableCheckBoxState(string slideId, TableData data, CheckBoxData cbData, string checkBoxId, bool isChecked)
        {
            PresentationPageConfig? slide = Slides.FirstOrDefault(s => s.Id == slideId);
            if (slide == null) return;

            var section = slide.Sections.FirstOrDefault(sec => sec.Table?.Id == data.Id);
            if(section == null) return;

            if (section.Table?.Cells.Count > 0)
            {
                var cells = section.Table.Cells;
                var node = JsonNode.Parse(cells[cbData.CellIndex].GetRawText())!.AsObject();
                node["IsChecked"] = isChecked;
                cells[cbData.CellIndex] = JsonSerializer.Deserialize<JsonElement>(node.ToJsonString());

                SaveSlidesToJson(slide);
            }

            // CheckBoxの状態が変わるたびに全チェック判定を更新
            UpdateAllTableCheckedState(slideId, data);
        }

        /// <summary>
        /// テーブル内のチェックボックスの全チェック判定を更新する。
        /// </summary>
        /// <param name="slideId"></param>
        /// <param name="data"></param>
        public void UpdateAllTableCheckedState(string slideId, TableData data)
        {
            var slide = Slides.FirstOrDefault(s => s.Id == slideId);
            if (slide == null) return;

            var section = slide.Sections.FirstOrDefault(sec => sec.Table?.Id == data.Id);
            if (section == null) return;

            var cells = section.Table?.Cells;
            if (cells == null || cells.Count <= 0) return;

            List<CheckBoxData> checkBoxes = new ();

            for (int i = 0; i < cells.Count; i++)
            {
                var cell = cells[i];
                if (cell.TryGetProperty("isChecked", out _) || cell.TryGetProperty("IsChecked", out _))
                {
                    Debug.WriteLine($"[DEBUG] cell: {i} のCheckBoxの状態を記録します");
                    var obj = JsonSerializer.Deserialize<CheckBoxData>(cell.GetRawText(), 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (obj != null && obj is CheckBoxData)
                    {
                        checkBoxes.Add(obj);
                    }
                }
            }

            // チェックボックスが存在しない場合は true 扱い
            bool allChecked = checkBoxes.Count == 0 || checkBoxes.All(cb => cb.IsChecked);

            // 辞書に結果を格納（既存なら上書き）
            PageCheckStates[slideId] = allChecked;

            // Dictionary変更通知
            OnPropertyChanged(nameof(PageCheckStates));
            // すべてのPageのCheckBox判定変更通知
            OnPropertyChanged(nameof(AllPagesChecked));
        }

        partial void OnCurrentSlideChanged(PresentationPageConfig? value)
        {
            if (value == null) return;

            int topPage = value.TopPageGlobalIndex;
            var ret = SectionPageCounts.FirstOrDefault(x => x.Value == topPage);

            if (SectionPageCounts.ContainsValue(topPage))
            {
                int sectionIndex = ret.Key;
                UpdateSidebar(sectionIndex);
            }
            else
            {
                SelectedMode = 0;
            }
        }

        private void UpdateSidebar(int sectionIndex)
        {
            if (_category == PresentationCategory.Aramashi)
            {
                SelectedMode = sectionIndex;
            }
            else if (_category == PresentationCategory.Others001)
            {
                SelectedMode = 11;
            }
            else if (_category == PresentationCategory.Others002)
            {
                SelectedMode = 12;
            }
            else if (_category == PresentationCategory.Others003)
            {
                SelectedMode = 13;
            }
            else if (_category == PresentationCategory.Others004)
            {
                SelectedMode = 14;
            }
            else if (_category == PresentationCategory.Others005)
            {
                //SelectedMode = 15;
            }
            else
            {
                SelectedMode = 0;
            }
        }

        /// <summary>
        /// 表示倍率を変更する。
        /// </summary>
        /// <param name="factor"></param>
        [RelayCommand]
        public void Zoom(double factor)
        {
            double newScale = Scale * factor;
            if (newScale < MinScale) newScale = MinScale;
            if (newScale > MaxScale) newScale = MaxScale;
            Scale = newScale;
        }

        /// <summary>
        /// 表示を拡大する。
        /// </summary>
        [RelayCommand]
        public void ZoomIn() => Zoom(1.1);

        /// <summary>
        /// 表示を縮小する。
        /// </summary>
        [RelayCommand]
        public void ZoomOut() => Zoom(1 / 1.1);

        /// <summary>
        /// 指定のページを表示する。
        /// </summary>
        /// <param name="index"></param>
        [RelayCommand]
        public void GoToSlide(int index)
        {
            if (index >= 0 && index < Slides.Count)
            {
                _index = index;
                CurrentSlide = Slides[_index];
                OnPropertyChanged(nameof(CanGoPrev));
                OnPropertyChanged(nameof(CanGoNext));
                //OnPropertyChanged(nameof(SlideIndex));
            }
        }

        /// <summary>
        /// １つ次のページを表示する。
        /// </summary>
        [RelayCommand]
        private void Next()
        {
            if (_index < Slides.Count - 1)
            {
                CurrentSlide = Slides[++_index];
                OnPropertyChanged(nameof(CanGoPrev));
                OnPropertyChanged(nameof(CanGoNext));
                //OnPropertyChanged(nameof(SlideIndex));
            }
        }

        /// <summary>
        /// １つ前のページを表示する。
        /// </summary>
        [RelayCommand]
        private void Prev()
        {
            if (_index > 0)
            {
                CurrentSlide = Slides[--_index];
                OnPropertyChanged(nameof(CanGoPrev));
                OnPropertyChanged(nameof(CanGoNext));
                //OnPropertyChanged(nameof(SlideIndex));
            }
        }

        /// <summary>
        /// 表示中の手順/項目の最初のページを表示する。
        /// </summary>
        [RelayCommand]
        private void GoToTopPage()
        {
            if(CurrentSlide == null) return;

            GoToSlide(CurrentSlide.TopPageGlobalIndex);
        }

        /// <summary>
        /// メインメニュー画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToMenu()
        {
            _nav.Navigate(new MenuViewModel(_nav, _dia));
        }

        /// <summary>
        /// 補償のあらまし画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToAramashiMenu()
        {
            var vm = new AramashiMenuViewModel(_nav, _dia, App.ButtonRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 各種資料画面に遷移する。
        /// </summary>
        [RelayCommand]
        private void GoToDocumentMenu()
        {
            var vm = new DocumentMenuViewModel(_nav, _dia, App.WorkRepository, App.WorkLandownerRepository, App.ButtonRepository);
            _nav.Navigate(vm);
        }

        /// <summary>
        /// 指定のセクションの最初のページを表示可能か判定する。
        /// 指定のセクションと現在表示中のセクションが同一の場合は遷移不可（false）とする。
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool CanGoToSection(int index)
        {
            if (CurrentSlide == null) return false;

            int topPage = CurrentSlide.TopPageGlobalIndex;
            var ret = SectionPageCounts.FirstOrDefault(x => x.Value == topPage);

            if (SectionPageCounts.ContainsValue(topPage))
            {
                int sectionIndex = ret.Key;

                if (sectionIndex == index)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        private void GoToSectionFromDifferentCategory(int sectionIndex)
        {
            var vm = new PresentationViewerViewModel(_nav, _dia, PresentationCategory.Aramashi, AramashiButtons, OthersButtons);
            vm.Scale = Scale;
            _nav.Navigate(vm);
            vm.GoToSlide(vm.GetSectionFirstPages(sectionIndex));
        }

        /// <summary>
        /// 用地補償の手順 1 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection1()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(1))
                {
                    GoToSlide(GetSectionFirstPages(1));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(1);
            }
        }

        /// <summary>
        /// 用地補償の手順 2 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection2()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(2))
                {
                    GoToSlide(GetSectionFirstPages(2));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(2);
            }
        }

        /// <summary>
        /// 用地補償の手順 3 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection3()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(3))
                {
                    GoToSlide(GetSectionFirstPages(3));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(3);
            }
        }

        /// <summary>
        /// 用地補償の手順 4 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection4()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(4))
                {
                    GoToSlide(GetSectionFirstPages(4));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(4);
            }
        }

        /// <summary>
        /// 用地補償の手順 5 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection5()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(5))
                {
                    GoToSlide(GetSectionFirstPages(5));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(5);
            }
        }

        /// <summary>
        /// 用地補償の手順 6 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection6()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(6))
                {
                    GoToSlide(GetSectionFirstPages(6));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(6);
            }
        }

        /// <summary>
        /// 用地補償の手順 7 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection7()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(7))
                {
                    GoToSlide(GetSectionFirstPages(7));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(7);
            }
        }

        /// <summary>
        /// 用地補償の手順 8 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection8()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(8))
                {
                    GoToSlide(GetSectionFirstPages(8));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(8);
            }
        }

        /// <summary>
        /// 用地補償の手順 9 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection9()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(9))
                {
                    GoToSlide(GetSectionFirstPages(9));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(9);
            }
        }

        /// <summary>
        /// 用地補償の手順 10 の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToSection10()
        {
            if (_category == PresentationCategory.Aramashi)
            {
                if (CanGoToSection(10))
                {
                    GoToSlide(GetSectionFirstPages(10));
                }
            }
            else
            {
                GoToSectionFromDifferentCategory(10);
            }
        }

        private void GoToOthersFromDifferentCategory(PresentationCategory category)
        {
            var vm = new PresentationViewerViewModel(_nav, _dia, category, AramashiButtons, OthersButtons);
            vm.Scale = Scale;
            _nav.Navigate(vm);
        }

        /// <summary>
        /// その他１の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToOthers001()
        {
            if (_category == PresentationCategory.Others001)
            {
            }
            else
            {
                GoToOthersFromDifferentCategory(PresentationCategory.Others001);
            }
        }

        /// <summary>
        /// その他２の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToOthers002()
        {
            if (_category == PresentationCategory.Others002)
            {
            }
            else
            {
                GoToOthersFromDifferentCategory(PresentationCategory.Others002);
            }
        }

        /// <summary>
        /// その他３の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToOthers003()
        {
            if (_category == PresentationCategory.Others003)
            {
            }
            else
            {
                GoToOthersFromDifferentCategory(PresentationCategory.Others003);
            }
        }

        /// <summary>
        /// その他４の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToOthers004()
        {
            if (_category == PresentationCategory.Others004)
            {
            }
            else
            {
                GoToOthersFromDifferentCategory(PresentationCategory.Others004);
            }
        }

        /// <summary>
        /// その他５の最初のページを表示する。（サイドバー用）
        /// </summary>
        [RelayCommand]
        private void GoToOthers005()
        {
            if (_category == PresentationCategory.Others005)
            {
            }
            else
            {
                //GoToOthersFromDifferentCategory(PresentationCategory.Others005);

                // 準備中ダイアログを表示する
                _messageDialog.ShowTestMessage();
            }
        }

        private void GoToDifferentCategorybyIndex(PresentationCategory category,int index)
        {
            var vm = new PresentationViewerViewModel(_nav, _dia, category, AramashiButtons, OthersButtons);
            vm.Scale = Scale;
            _nav.Navigate(vm);
            vm.GoToSlide(index);
        }

        /// <summary>
        /// 1つ前にリンクを押下したページを表示する。
        /// </summary>
        [RelayCommand]
        private void GoBackToLink()
        {
            var backState = _nav.PopPresentationPageState();

            if (backState != null)
            {
                // 表示するページと現在のページのカテゴリが同一の場合
                if (backState.Category == _category)
                {
                    GoToSlide(backState.Index);
                    // リンク元に戻るボタンの表示状態を設定する
                    if (_nav.GetPresentationPageStatesCount() == 0)
                    {
                        CanGoBackToLink = false;
                    }
                }
                // それ以外の場合
                else
                {
                    GoToDifferentCategorybyIndex(backState.Category, backState.Index);
                }
            }
            else
            {
                _messageDialog.ShowMessage("表示可能なページがありません。");
                CanGoBackToLink = false;

            }
        }

        private void GoToSectionByIndex(int sectionIndex, int pageIndex)
        {
            // セクションの全体における最初のページ番号を取得
            if (SectionPageCounts.TryGetValue(sectionIndex, out int firstPageIndex))
            {
                // 指定のページの全体におけるページ番号を取得
                int globalIndex = firstPageIndex + pageIndex;

                // 現在表示中のカテゴリが用地補償の手順の場合
                if (_category == PresentationCategory.Aramashi)
                {
                    // 指定のページが現在表示中のページではない場合
                    if (_index != globalIndex)
                    {
                        _nav.PushPresentationPageStates(_category, _index);
                        CanGoBackToLink = true;
                        GoToSlide(globalIndex);
                    }
                }
                // それ以外の場合
                else
                {
                    _nav.PushPresentationPageStates(_category, _index);
                    GoToDifferentCategorybyIndex(PresentationCategory.Aramashi, globalIndex);
                }
            }
            else
            {
                Debug.WriteLine($"用地補償の手順{sectionIndex}の指定の最初のページを取得できません。");
                _messageDialog.ShowMessage($"指定のページを表示できません。");
                return;
            }
        }

        /// <summary>
        /// 用地補償の手順 1 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection1ByIndex(int pageIndex)
        {
            GoToSectionByIndex(1, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 2 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection2ByIndex(int pageIndex)
        {
            GoToSectionByIndex(2, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 3 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection3ByIndex(int pageIndex)
        {
            GoToSectionByIndex(3, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 4 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection4ByIndex(int pageIndex)
        {
            GoToSectionByIndex(4, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 5 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection5ByIndex(int pageIndex)
        {
            GoToSectionByIndex(5, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 6 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection6ByIndex(int pageIndex)
        {
            GoToSectionByIndex(6, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 7 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection7ByIndex(int pageIndex)
        {
            GoToSectionByIndex(7, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 8 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection8ByIndex(int pageIndex)
        {
            GoToSectionByIndex(8, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 9 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection9ByIndex(int pageIndex)
        {
            GoToSectionByIndex(9, pageIndex);
        }

        /// <summary>
        /// 用地補償の手順 10 の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToSection10ByIndex(int pageIndex)
        {
            GoToSectionByIndex(10, pageIndex);
        }

        private void GoToOthersByIndex(PresentationCategory category, int pageIndex)
        {
            if (_category == category)
            {
                if (_index != pageIndex)
                {
                    _nav.PushPresentationPageStates(_category, _index);
                    CanGoBackToLink = true;
                    GoToSlide(pageIndex);
                }
            }
            else
            {
                _nav.PushPresentationPageStates(_category, _index);
                GoToDifferentCategorybyIndex(category, pageIndex);
            }
        }

        /// <summary>
        /// その他１の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        [RelayCommand]
        private void GoToOthers001ByIndex(int pageIndex)
        {
            GoToOthersByIndex(PresentationCategory.Others001, pageIndex);
        }

        /// <summary>
        /// その他２の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        /// <param name="pageIndex"></param>
        [RelayCommand]
        private void GoToOthers002ByIndex(int pageIndex)
        {
            GoToOthersByIndex(PresentationCategory.Others002, pageIndex);
        }

        /// <summary>
        /// その他３の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        /// <param name="pageIndex"></param>
        [RelayCommand]
        private void GoToOthers003ByIndex(int pageIndex)
        {
            GoToOthersByIndex(PresentationCategory.Others003, pageIndex);
        }

        /// <summary>
        /// その他４の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        /// <param name="pageIndex"></param>
        [RelayCommand]
        private void GoToOthers004ByIndex(int pageIndex)
        {
            GoToOthersByIndex(PresentationCategory.Others004, pageIndex);
        }

        /// <summary>
        /// その他５の指定のページを表示する。（リンクテキスト用）
        /// </summary>
        /// <param name="pageIndex"></param>
        [RelayCommand]
        private void GoToOthers005ByIndex(int pageIndex)
        {
            //GoToOthersByIndex(PresentationCategory.Others005, pageIndex);
            _messageDialog.ShowTestMessage();
        }

        /// <summary>
        /// 画像プレビュー画面に指定の画像を表示する。
        /// </summary>
        /// <param name="imagePath"></param>
        [RelayCommand]
        private void PreviewImage(string imagePath)
        {
            if (!File.Exists(imagePath))
            {
                Debug.WriteLine($"[ERROR] 画像ファイルが存在しません。{imagePath}");
                _messageDialog.ShowMessage("画像ファイルが存在しないため表示できません。");
                return;
            }

            try
            {
                Debug.WriteLine($"[DEBUG] 画像ファイルを開きます。{imagePath}");
                _file.OpenFile(imagePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] 画像ファイルの表示に失敗しました。{imagePath}");
                Debug.WriteLine($"[ERROR] {ex}");
                _messageDialog.ShowMessage("画像ファイルを表示できません。");
                throw;
            }
        }

        /// <summary>
        /// 相続の概要画面を表示する。
        /// </summary>
        /// <param name="imagePath"></param>
        [RelayCommand]
        private void ShowInheritanceOverview(string imagePath)
        {
            _dia.ShowWindow<InheritanceOverviewViewModel>();
        }

        /// <summary>
        /// 署名画面を表示する。
        /// </summary>
        /// <param name="editedSignMessage"></param>
        /// <returns></returns>
        [RelayCommand]
        private async Task EditSignatureAsync(string editedSignMessage)
        {

            if (AllPagesChecked == false)
            {
                //メッセージウィンドウを表示
                _messageDialog.ShowMessage("チェックされていない項目があります");
            }
            else
            {
                if(_category == PresentationCategory.Others001 || _category == PresentationCategory.Others002)
                {
                    // DialogService を使ってモーダル Window を開く
                    var result = await _dia.ShowDialogAsync<SignatureViewModel, string>(editedSignMessage, _jsonPathList[0], _category);
                }
                else
                {
                    _messageDialog.ShowMessage("署名データを作成できません");
                    Debug.WriteLine($"[DEBUG] PresentationNameがNULLです");
                    return;
                }
            }
        }

        /// <summary>
        /// 指定の外部リンクをデフォルトのブラウザで開く。
        /// </summary>
        /// <param name="url"></param>
        [RelayCommand]
        private void OpenUrl(string url)
        {
            if (_messageDialog.ShowConfirm($"外部サイトをブラウザで開きます。よろしいですか？"))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                    Debug.WriteLine($"[DEBUG] 外部サイトをブラウザで開きます :{url}");
                }
                catch (Exception ex)
                {
                    _messageDialog.ShowMessage($"以下の外部サイトをブラウザで開くことができません。\n{url}");
                    Debug.WriteLine($"[ERROR] 外部サイトをブラウザで開くことができません :{url}");
                    Debug.WriteLine($"[ERROR] {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 指定の項目のPDF仕様選択画面を開く。
        /// </summary>
        /// <param name="folderName"></param>
        [RelayCommand]
        private void OpenDocuments(string folderName)
        {
            if (string.IsNullOrWhiteSpace(folderName))
            {
                Debug.WriteLine($"[ERROR] folderNameが空です");
                _messageDialog.ShowMessage("ファイルを表示できません。");
                return;
            }

            var direPath = Path.Combine(_path.OthersDocumentDire, folderName);
            var list = _file.GetFiles(direPath);

            if (list.Count <= 0)
            {
                Debug.WriteLine($"[ERROR] ファイルが存在しません {direPath}");
                _messageDialog.ShowMessage("ファイルが存在しません。");
            }
            else
            {
                // 非モーダル表示
                _dia.ShowWindow<DocumentSelectViewModel>(list);
            }
        }

        private void OpenOthersDocument(string path)
        {
            if (!Path.Exists(path))
            {
                Debug.WriteLine($"[ERROR] ファイルが存在しません {path}");
                _messageDialog.ShowMessage("ファイルが存在しません。");
                return;
            }

            if (_messageDialog.ShowConfirm($"ファイルを開きます。よろしいですか？"))
            {
                try
                {
                    Debug.WriteLine($"[[DEBUG] ファイルを開きます {path}");
                    _file.OpenFile(path);
                }
                catch (FileNotFoundException ex)
                {
                    Debug.WriteLine($"[ERROR] ファイルが存在しません {path}");
                    _messageDialog.ShowMessage("ファイルが存在しません。");
                    Debug.WriteLine(ex);
                    throw;
                }
                catch (UnauthorizedAccessException ex)
                {
                    Debug.WriteLine($"[ERROR] ファイルにアクセス権限がありません {path}");
                    _messageDialog.ShowMessage("ファイルにアクセス権限がありません。");
                    Debug.WriteLine(ex);
                    throw;
                }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    Debug.WriteLine($"[ERROR] ファイルを開くことができません {path}");
                    _messageDialog.ShowMessage("ファイルを開くことができません。");
                    Debug.WriteLine(ex);
                    throw;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ERROR] ファイルの表示時に予期せぬエラーが発生しました {path}");
                    _messageDialog.ShowMessage("ファイルの表示時に予期せぬエラーが発生しました。");
                    Debug.WriteLine(ex);
                    throw;
                }
            }
        }

        /// <summary>
        /// その他３の指定の資料を表示する。
        /// </summary>
        /// <param name="fileName"></param>
        [RelayCommand]
        private void OpenOthers003Document(string fileName)
        {
            // パスを生成する
            var path = Path.Combine(_path.Others003DocumentDire, fileName);
            OpenOthersDocument(path);
        }

        /// <summary>
        /// その他４の指定の資料を表示する。
        /// </summary>
        /// <param name="fileName"></param>
        [RelayCommand]
        private void OpenOthers004Document(string fileName)
        {
            // パスを生成する
            var path = Path.Combine(_path.Others004DocumentDire, fileName);
            OpenOthersDocument(path);
        }

        /// <summary>
        /// 動画再生画面に現在表示中のページの手順/項目の個別動画を表示する。
        /// </summary>
        [RelayCommand]
        private void OpenVideoPlayer()
        {
            if (CurrentSlide == null) { return; }

            string path = string.Empty;

            if (_category == PresentationCategory.Aramashi)
            {
                path = _path.GetMediaPartsPath(CurrentSlide.SectionIndex);
            }
            else if (_category == PresentationCategory.Others001)
            {
                path = _path.GetMediaPartsPath(11);
            }
            else if (_category == PresentationCategory.Others002)
            {
                path = _path.GetMediaPartsPath(12);
            }

            if(!Path.Exists(path))
            {
                _messageDialog.ShowMessage("動画ファイルが存在しません。");
                Debug.WriteLine($"[ERROR] 動画ファイルが存在しません: {path}");
                return;
            }
            _video.OpenAramashiPartVideo(path);
        }
    }
}
