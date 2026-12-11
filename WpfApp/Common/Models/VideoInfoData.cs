using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp.Common.Models
{
    /// <summary>
    /// 動画ファイルに紐付けられた情報を保持するクラス。（管理メニュー一覧表示用）
    /// </summary>
    public partial class VideoInfoData : ObservableObject
    {
        /// <summary>
        /// 動画ファイルが紐付けられた項目の名称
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
