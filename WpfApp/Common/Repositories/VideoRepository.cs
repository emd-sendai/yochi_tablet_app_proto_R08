using Microsoft.Data.Sqlite;
using System.Globalization;
using WpfApp.Common.Models;
using WpfApp.Common.Repositories.Interfaces;
using WpfApp.Services;

namespace WpfApp.Common.Repositories
{
    public class VideoRepository : IVideoRepository
    {
        // SQLパラメータ名
        private const string ParamId = "$VideoId";
        private const string ParamDurationMilliseconds = "$DurationMilliseconds";
        private const string ParamCreatedAt = "$CreatedAt";
        private const string ParamUpdatedAt = "$UpdatedAt";
        // SQLカラム名
        private const string ColumnId = "VideoId";
        private const string ColumnDurationMilliseconds = "DurationMilliseconds";
        private const string ColumnCreatedAt = "CreatedAt";
        private const string ColumnUpdatedAt = "UpdatedAt";
        // DateTime用データフォーマット
        private const string DataFormat = "yyyy-MM-dd HH:mm:ss.fff";

        private readonly DatabaseService _database;

        public VideoRepository(DatabaseService database)
        {
            _database = database;
        }

        public async Task<bool> ExistsAsync()
        {
            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                SELECT 1
                FROM Videos
                WHERE VideoId = 1;
                """;
            await using var command = new SqliteCommand(sql, connection);
            var ret = await command.ExecuteScalarAsync();
            return Convert.ToInt32(ret) == 1;
        }

        public async Task<int> InsertAsync(VideoData video)
        {
            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                INSERT INTO Videos
                (
                    DurationMilliseconds,
                    CreatedAt,
                    UpdatedAt
                )
                VALUES
                (
                    $DurationMilliseconds,
                    $CreatedAt,
                    $UpdatedAt
                );
                """;

            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue(ParamDurationMilliseconds, video.DurationMilliseconds);
            command.Parameters.AddWithValue(ParamCreatedAt, video.CreatedAt.ToString(DataFormat, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue(ParamUpdatedAt, video.UpdatedAt.ToString(DataFormat, CultureInfo.InvariantCulture));
            var ret = await command.ExecuteNonQueryAsync();
            return ret;
        }

        public async Task<int> UpdateAsync(VideoData video)
        {
            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                UPDATE Videos
                SET
                    DurationMilliseconds = $DurationMilliseconds,
                    UpdatedAt = $UpdatedAt
                WHERE
                    VideoId = $VideoId;
                """;

            await using var command = new SqliteCommand( sql, connection);
            command.Parameters.AddWithValue(ParamDurationMilliseconds, video.DurationMilliseconds);
            command.Parameters.AddWithValue(ParamUpdatedAt, video.UpdatedAt.ToString(DataFormat, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue(ParamId, video.VideoId);
            var ret = await command.ExecuteNonQueryAsync();
            return ret;
        }

        public async Task<VideoData?> GetByIdAsync(int videoId)
        {
            await using var connection = await _database.CreateConnectionAsync();

            string sql = """
                SELECT
                    VideoId,
                    DurationMilliseconds,
                    CreatedAt,
                    UpdatedAt
                FROM
                    Videos
                WHERE
                    VideoId = $VideoId;
                """;

            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue(ParamId, videoId);
            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            var video = new VideoData()
            {
                VideoId = reader.GetInt32(reader.GetOrdinal(ColumnId)),
                DurationMilliseconds = reader.GetInt64(reader.GetOrdinal(ColumnDurationMilliseconds)),
                CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal(ColumnCreatedAt))),
                UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal(ColumnUpdatedAt)))
            };
            return video;
        }
    }
}
