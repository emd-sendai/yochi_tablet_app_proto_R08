using CommunityToolkit.Mvvm.ComponentModel;
using WpfApp.Screens.Admin.Enums;

namespace WpfApp.Screens.Admin.Models
{
    public partial class AramashiCategoryData : ObservableObject
    {
        [ObservableProperty]
        private AramashiCategory category;

        [ObservableProperty]
        private string categoryName = string.Empty;
    }
}
