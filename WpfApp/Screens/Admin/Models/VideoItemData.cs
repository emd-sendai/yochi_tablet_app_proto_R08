using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp.Screens.Admin.Models
{
    /// <summary>
    /// 動画ファイル差し替え時に使用する情報を保持するクラス。
    /// </summary>
    public partial class VideoItemData : ObservableObject
    {
        /// <summary>
        /// 差し替え時用の仮Id（各ボタンのIdとは関連しない）
        /// </summary>
        [ObservableProperty]
        private int itemId;

        /// <summary>
        /// 動画ファイルが紐付けられた項目（統合版動画(ItemId:1)以外はボタンの名称に対応する）の名称
        /// </summary>
        [ObservableProperty]
        private string label = string.Empty;

        /// <summary>
        /// 動画ファイルパス
        /// </summary>
        [ObservableProperty]
        private string filePath = string.Empty;
    }
}
