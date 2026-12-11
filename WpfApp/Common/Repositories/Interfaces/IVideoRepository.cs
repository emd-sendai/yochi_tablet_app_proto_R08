using WpfApp.Common.Models;

namespace WpfApp.Common.Repositories.Interfaces
{
    public interface IVideoRepository
    {
        Task<bool> ExistsAsync();

        Task<int> InsertAsync(VideoData video);

        Task<int> UpdateAsync(VideoData video);

        Task<VideoData?> GetByIdAsync(int videoId);
    }
}
