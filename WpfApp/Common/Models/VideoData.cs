using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp.Common.Models
{
    /// <summary>
    /// 動画ファイルのデータを格納するクラス。
    /// </summary>
    public partial class VideoData : ObservableObject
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
