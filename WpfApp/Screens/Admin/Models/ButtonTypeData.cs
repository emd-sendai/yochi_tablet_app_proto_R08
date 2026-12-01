using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp.Screens.Admin.Models
{
    public partial class ButtonTypeData : ObservableObject
    {
        [ObservableProperty]
        private int type;

        [ObservableProperty]
        private string typeName = string.Empty;
    }
}
