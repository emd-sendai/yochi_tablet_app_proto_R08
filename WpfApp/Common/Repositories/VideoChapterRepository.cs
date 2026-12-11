using Microsoft.Data.Sqlite;
using System.Globalization;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Services;

namespace WpfApp.Common.Repositories
{
    public class VideoChapterRepository : IVideoChapterRepository
    {
        // 次のChapterId取得用SELECT文
        private const string SelectChapterIdSql = """
            SELECT COALESCE(MAX(ChapterId), 0) + 1
            FROM
                VideoChapters
            WHERE
                VideoId = $VideoId;
            """;

        // INSERT文
        private const string InsertSql = """
            INSERT INTO VideoChapters
            (
                VideoId,
                ChapterId,
                Title,
                StartMilliseconds,
                CreatedAt,
                UpdatedAt
            )
            VALUES
            (
                $VideoId,
                $ChapterId,
                $Title,
                $StartMilliseconds,
                $CreatedAt,
                $UpdatedAt
            );
            """;

        // SQLパラメータ名
        private const string ParamVideoId = "$VideoId";
        private const string ParamChapterId = "$ChapterId";
        private const string ParamTitle = "$Title";
        private const string ParamStartMilliseconds = "$StartMilliseconds";
        private const string ParamCreatedAt = "$CreatedAt";
        private const string ParamUpdatedAt = "$UpdatedAt";
        // SQLカラム名
        private const string ColumnVideoId = "VideoId";
        private const string ColumnChapterId = "ChapterId";
        private const string ColumnTitle = "Title";
        private const string ColumnStartMilliseconds = "StartMilliseconds";
        private const string ColumnCreatedAt = "CreatedAt";
        private const string ColumnUpdatedAt = "UpdatedAt";
        // DateTime用データフォーマット
        private const string DataFormat = "yyyy-MM-dd HH:mm:ss.fff";

        private readonly DatabaseService _database;

        public VideoChapterRepository(DatabaseService database)
        {
            _database = database;
        }

        public async Task<int> InsertAndGetChapterIdAsync(VideoChapterData chapter)
        {
            await using var connection = await _database.CreateConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                int nextChapterId;

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = SelectChapterIdSql;

                    command.Parameters.AddWithValue(ParamVideoId, chapter.VideoId);
                    nextChapterId = Convert.ToInt32(await command.ExecuteScalarAsync());
                }

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = InsertSql;

                    command.Parameters.AddWithValue(ParamVideoId, chapter.VideoId);
                    command.Parameters.AddWithValue(ParamChapterId, nextChapterId);
                    command.Parameters.AddWithValue(ParamTitle, chapter.Title);
                    command.Parameters.AddWithValue(ParamStartMilliseconds, chapter.StartMilliseconds);
                    command.Parameters.AddWithValue(ParamCreatedAt, chapter.CreatedAt.ToString(DataFormat, CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue(ParamUpdatedAt, chapter.UpdatedAt.ToString(DataFormat, CultureInfo.InvariantCulture));
                    await command.ExecuteNonQueryAsync();
                }
                await transaction.CommitAsync();
                return nextChapterId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> InsertRangeAsync(int videoId, List<VideoChapterData> chapters)
        {
            await using var connection = await _database.CreateConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                int nextChapterId;

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = SelectChapterIdSql;

                    command.Parameters.AddWithValue(ParamVideoId, videoId);
                    nextChapterId = Convert.ToInt32(await command.ExecuteScalarAsync());
                }

                int cnt = 0;

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = InsertSql;

                    // 固定のパラメータと値を設定
                    command.Parameters.AddWithValue(ParamVideoId, videoId);
                    // パラメータのみを設定
                    command.Parameters.Add(ParamChapterId, SqliteType.Integer);
                    command.Parameters.Add(ParamTitle, SqliteType.Text);
                    command.Parameters.Add(ParamStartMilliseconds, SqliteType.Integer);
                    command.Parameters.Add(ParamCreatedAt, SqliteType.Text);
                    command.Parameters.Add(ParamUpdatedAt, SqliteType.Text);

                    foreach (var chapter in chapters)
                    {
                        command.Parameters[ParamChapterId].Value = nextChapterId;
                        command.Parameters[ParamTitle].Value = chapter.Title;
                        command.Parameters[ParamStartMilliseconds].Value = chapter.StartMilliseconds;
                        command.Parameters[ParamCreatedAt].Value = chapter.CreatedAt.ToString(DataFormat, CultureInfo.InvariantCulture);
                        command.Parameters[ParamUpdatedAt].Value = chapter.UpdatedAt.ToString(DataFormat, CultureInfo.InvariantCulture);
                        cnt += await command.ExecuteNonQueryAsync();
                        nextChapterId++;
                    }
                }
                await transaction.CommitAsync();
                return cnt;
            }
            catch
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch
                {

                }
                throw;
            }
        }

        public async Task<int> UpdateAsync(VideoChapterData chapter)
        {
            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                UPDATE VideoChapters
                SET
                    Title = $Title,
                    StartMilliseconds = $StartMilliseconds,
                    UpdatedAt = $UpdatedAt
                WHERE
                    VideoId = $VideoId
                    AND ChapterId = $ChapterId;
                """;

            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue(ParamTitle, chapter.Title);
            command.Parameters.AddWithValue(ParamStartMilliseconds, chapter.StartMilliseconds);
            command.Parameters.AddWithValue(ParamUpdatedAt, chapter.UpdatedAt.ToString(DataFormat, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue(ParamVideoId, chapter.VideoId);
            command.Parameters.AddWithValue(ParamChapterId, chapter.ChapterId);
            var ret = await command.ExecuteNonQueryAsync();
            return ret;
        }

        public async Task<int> DeleteAsync(VideoChapterData chapter)
        {
            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                DELETE FROM
                    VideoChapters
                WHERE
                    VideoId = $VideoId
                    AND ChapterId = $ChapterId;
                """;

            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue(ParamVideoId, chapter.VideoId);
            command.Parameters.AddWithValue(ParamChapterId, chapter.ChapterId);
            var ret = await command.ExecuteNonQueryAsync();
            return ret;
        }

        public async Task<List<VideoChapterData>> GetByVideoIdAsync(int videoId)
        {
            var ret = new List<VideoChapterData>();

            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                SELECT
                    VideoId,
                    ChapterId,
                    Title,
                    StartMilliseconds,
                    CreatedAt,
                    UpdatedAt
                FROM
                    VideoChapters
                WHERE
                    VideoId = $VideoId
                ORDER BY StartMilliseconds;
                """;

            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue(ParamVideoId, videoId);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var videoChapter = new VideoChapterData()
                {
                    VideoId = reader.GetInt32(reader.GetOrdinal(ColumnVideoId)),
                    ChapterId = reader.GetInt32(reader.GetOrdinal(ColumnChapterId)),
                    Title = reader.GetString(reader.GetOrdinal(ColumnTitle)),
                    StartMilliseconds = reader.GetInt64(reader.GetOrdinal(ColumnStartMilliseconds)),
                    CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal(ColumnCreatedAt))),
                    UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal(ColumnUpdatedAt)))
                };
                ret.Add(videoChapter);
            }
            return ret;
        }
    }
}
