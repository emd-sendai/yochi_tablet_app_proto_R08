using MaterialDesignThemes.Wpf;
using System.Windows;
using WpfApp.Screens.Admin.ViewModels;

namespace WpfApp.Screens.Admin.Views
{
    /// <summary>
    /// ButtonEditWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class ButtonEditWindow : Window
    {
        public ButtonEditWindow(ButtonEditViewModel vm, int type)
        {
            InitializeComponent();

            DataContext = vm;

            InitializeControls(type);

            vm.FocusLine1Requested += () =>
            {
                Line1TextBox.Focus();
            };

            vm.ConfirmRequested += () =>
            {
                DialogResult = true;
            };

            vm.CancelRequested += () =>
            {
                DialogResult = false;
            };
        }

        private void InitializeControls(int type)
        {
            string styleName = string.Empty;
            int maxLength = 1;
            string hintText = "文字以内で入力してください";

            switch (type)
            {
                case 1:
                    styleName = "AramashiPreviewButtonStyle";
                    maxLength = 10;
                    break;
                case 2:
                    styleName = "OthersPreviewButtonStyle";
                    maxLength = 6;
                    break;
                case 3:
                    styleName = "DocumentWorksPreviewButtonStyle";
                    maxLength = 7;
                    break;
                case 4:
                    styleName = "DocumentLandownerPreviewButtonStyle";
                    maxLength = 7;
                    break;
                case 5:
                    styleName = "DocumentWorksPreviewButtonStyle";
                    maxLength = 7;
                    break;
                case 6:
                    styleName = "DocumentLandownerPreviewButtonStyle";
                    maxLength = 7;
                    break;
            }

            // プレビューボタンのスタイル
            if (Application.Current.TryFindResource(styleName) is Style style)
            {
                PreviewButton.Style = style;
            }
            // 各行のテキストボックスの最大文字数
            Line1TextBox.MaxLength = maxLength;
            HintAssist.SetHint(Line1TextBox, maxLength + hintText);
            Line2TextBox.MaxLength = maxLength;
            HintAssist.SetHint(Line2TextBox, maxLength + hintText);
            Line3TextBox.MaxLength = maxLength;
            HintAssist.SetHint(Line3TextBox, maxLength + hintText);
        }
    }
}
