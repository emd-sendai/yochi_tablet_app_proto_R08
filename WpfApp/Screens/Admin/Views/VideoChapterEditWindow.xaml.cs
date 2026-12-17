using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using WpfApp.Screens.Admin.ViewModels;

namespace WpfApp.Screens.Admin.Views
{
    /// <summary>
    /// VideoChapterEditWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class VideoChapterEditWindow : Window
    {
        private static readonly Regex _numberOnly = new(@"^[0-9]*$");

        public VideoChapterEditWindow(VideoChapterEditViewModel vm)
        {
            InitializeComponent();

            DataContext = vm;

            vm.FocusTitleRequested += () =>
            {
                TitleTextBox.Focus();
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

        private void NumberOnlyTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberOnly.IsMatch(e.Text);
        }

        private void NumberOnlyTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (!e.SourceDataObject.GetDataPresent(DataFormats.Text))
            {
                e.CancelCommand();
                return;
            }

            var text = e.SourceDataObject.GetData(DataFormats.Text) as string;

            if (text is null || !_numberOnly.IsMatch(text))
            {
                e.CancelCommand();
            }
        }

        private void NumberOnlyTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // 編集、移動は許可
            if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Tab || e.Key == Key.Left || e.Key == Key.Right 
                || e.Key == Key.Home || e.Key == Key.End || e.Key == Key.Enter)
            {
                return;
            }
        }
    }
}
