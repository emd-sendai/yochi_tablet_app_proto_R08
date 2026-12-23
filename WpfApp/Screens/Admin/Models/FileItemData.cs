using CommunityToolkit.Mvvm.ComponentModel;
using WpfApp.Common.Models;

namespace WpfApp.Screens.Admin.Models
{
    public partial class FileItemData : ObservableObject
    {
        private const string _aramashi = "補償のあらまし";
        private const string _document = "各種資料";
        private const string _adminDocument = "管理資料";

        [ObservableProperty]
        private string fileName = string.Empty;

        [ObservableProperty]
        private DateTime lastWriteTime;

        [ObservableProperty]
        private int buttonType;

        [ObservableProperty]
        private int buttonId;

        private string ButtonLabel = string.Empty;

        [ObservableProperty]
        private string screenName = string.Empty;

        [ObservableProperty]
        private string categoryName = string.Empty;

        [ObservableProperty]
        private string aramashiButtonLabel = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FormattedWorkId))]
        private int workId;

        public string FormattedWorkId => WorkId.ToString("D6");

        [ObservableProperty]
        private string workName = string.Empty;

        [ObservableProperty]
        private string workButtonLabel = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FormattedLandownerId))]
        private int landownerId;

        public string FormattedLandownerId => LandownerId.ToString("D6");

        [ObservableProperty]
        private string landownerName = string.Empty;

        [ObservableProperty]
        private string landownerButtonLabel = string.Empty;

        public FileItemData(FileData file, ButtonData button)
        {
            this.FileName = file.FileName;
            this.LastWriteTime = file.LastWriteTime;

            this.ButtonType = button.Type;
            this.ButtonId = button.Id;
            this.ButtonLabel = button.SidebarLabelText;
            SetScreenName();
        }

        public FileItemData(FileData file, ButtonData button, WorkData work)
        {
            this.FileName = file.FileName;
            this.LastWriteTime = file.LastWriteTime;

            this.ButtonType = button.Type;
            this.ButtonId = button.Id;
            this.ButtonLabel = button.SidebarLabelText;
            SetScreenName();

            this.WorkId = work.WorkId;
            this.WorkName = work.WorkName;
        }

        public FileItemData(FileData file, ButtonData button, WorkLandownerData workLandowner)
        {
            this.FileName = file.FileName;
            this.LastWriteTime = file.LastWriteTime;

            this.ButtonType = button.Type;
            this.ButtonId = button.Id;
            this.ButtonLabel = button.SidebarLabelText;
            SetScreenName();

            this.WorkId = workLandowner.WorkId;
            this.WorkName = workLandowner.WorkName;

            this.LandownerId = workLandowner.LandownerId;
            this.LandownerName = workLandowner.LandownerName;
        }

        private void SetScreenName()
        {
            switch (ButtonType)
            {
                case 0:
                    ScreenName = _aramashi;
                    CategoryName = ButtonLabel;
                    break;
                case 1:
                    ScreenName = _aramashi;
                    CategoryName = "用地補償の手順";
                    AramashiButtonLabel = ButtonLabel;
                    break;
                case 2:
                    ScreenName = _aramashi;
                    CategoryName = "その他";
                    AramashiButtonLabel = ButtonLabel;
                    break;
                case 3:
                    ScreenName = _document;
                    CategoryName = "事業全般資料";
                    WorkButtonLabel = ButtonLabel;
                    break;
                case 4:
                    ScreenName = _document;
                    CategoryName = "地権者個別資料";
                    LandownerButtonLabel = ButtonLabel;
                    break;
                case 5:
                    ScreenName = _adminDocument;
                    CategoryName = "事業全般管理資料";
                    WorkButtonLabel = ButtonLabel;
                    break;
                case 6:
                    ScreenName = _adminDocument;
                    CategoryName = "地権者個別管理資料";
                    LandownerButtonLabel = ButtonLabel;
                    break;
            }
        }
    }
}
