using WpfApp.Common.Models;

namespace WpfApp.Common.Repositories.Interfaces
{
    public interface IVideoChapterRepository
    {
        Task<int> InsertAndGetChapterIdAsync(VideoChapterData chapter);

        Task<int> InsertRangeAsync(int videoId, List<VideoChapterData> chapters);

        Task<int> UpdateAsync(VideoChapterData chapter);

        Task<int> DeleteAsync(VideoChapterData chapter);

        Task<List<VideoChapterData>> GetByVideoIdAsync(int videoId);
    }
}
