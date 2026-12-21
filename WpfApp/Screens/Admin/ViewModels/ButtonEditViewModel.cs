using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp.Screens.Admin.Enums;

namespace WpfApp.Screens.Admin.ViewModels
{
    public partial class ButtonEditViewModel : ObservableObject
    {
        private readonly ButtonTypeCategory _category;

        public event Action? FocusLine1Requested;
        public event Action? ConfirmRequested;
        public event Action? CancelRequested;

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        [ObservableProperty]
        private string errorMessage = string.Empty;

        /// <summary>
        /// ボタンコンテント（各行を結合したもの）
        /// </summary>
        [ObservableProperty]
        private string content = string.Empty;

        /// <summary>
        /// １行目
        /// </summary>
        [ObservableProperty]
        private string line1 = string.Empty;

        /// <summary>
        /// ２行目
        /// </summary>
        [ObservableProperty]
        private string line2 = string.Empty;

        /// <summary>
        /// ３行目
        /// </summary>
        [ObservableProperty]
        private string line3 = string.Empty;

        [ObservableProperty]
        private bool isLine1Error = false;

        [ObservableProperty]
        private bool isLine2Error = false;

        [ObservableProperty]
        private bool isLine3Error = false;

        [ObservableProperty]
        private bool isLine3Visible = true;

        public ButtonEditViewModel(string content, ButtonTypeCategory category)
        {
            _category = category;
            SetLines(content);
        }

        private void SetLines(string content)
        {
            if (_category == ButtonTypeCategory.Aramashi)
            {
                var lines = (content ?? "").Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                Line1 = lines.ElementAtOrDefault(0) ?? "";
                Line2 = lines.ElementAtOrDefault(1) ?? "";
                Line3 = lines.ElementAtOrDefault(2) ?? "";
            }
            else if (_category == ButtonTypeCategory.Document || _category == ButtonTypeCategory.AdminDocument)
            {
                var lines = (content ?? "").Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                Line1 = lines.ElementAtOrDefault(0) ?? "";
                Line2 = lines.ElementAtOrDefault(1) ?? "";
                IsLine3Visible = false;
            }
        }

        private void UpdateContent()
        {
            if (_category == ButtonTypeCategory.Aramashi)
            {
                Content = string.Join("\n", new[] { Line1, Line2, Line3 }.Where(l => !string.IsNullOrWhiteSpace(l)));
            }
            else if (_category == ButtonTypeCategory.Document || _category == ButtonTypeCategory.AdminDocument)
            {
                Content = string.Join("\n", new[] { Line1, Line2}.Where(l => !string.IsNullOrWhiteSpace(l)));
            }
        }

        partial void OnLine1Changed(string value)
        {
            UpdateContent();
        }

        partial void OnLine2Changed(string value)
        {
            UpdateContent();
        }

        partial void OnLine3Changed(string value)
        {
            UpdateContent();
        }

        [RelayCommand]
        private void Confirm()
        {
            ClearErrorMessage();

            // 全て空欄の場合
            if (IsAllLineNotNullOrWhiteSpace()) { return; }

            ConfirmRequested?.Invoke();
        }

        private void ClearErrorMessage()
        {
            ErrorMessage = string.Empty;
            IsLine1Error = false;
            IsLine2Error = false;
            IsLine3Error = false;
        }

        private bool IsAllLineNotNullOrWhiteSpace()
        {
            if (string.IsNullOrWhiteSpace(Line1) && string.IsNullOrWhiteSpace(Line2) && string.IsNullOrWhiteSpace(Line3))
            {
                ErrorMessage = "いずれかの行に1文字以上入力してください。（スペースのみ不可）";
                IsLine1Error = true;
                IsLine2Error = true;
                IsLine3Error = true;
                FocusLine1Requested?.Invoke();
                return true;
            }
            else
            {
                return false;
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            CancelRequested?.Invoke();
        }
    }
}
