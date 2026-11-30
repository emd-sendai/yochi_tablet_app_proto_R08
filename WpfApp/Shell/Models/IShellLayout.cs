namespace WpfApp.Shell.Models
{
    public interface IShellLayout
    {
        Type HeaderType { get; }
        
        Type SidebarType { get; }

        string Title { get; set; }

        int SelectedMode { get; set; }
    }
}
