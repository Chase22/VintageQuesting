using System.IO;
using Microsoft.Data.Sqlite;
using VintageQuesting.api;
using Vintagestory.API.Common;

namespace VintageQuesting.storage;

public class VintageQuestingSQLiteDB : IQuestStorage
{
    private readonly System.Threading.Lock dbLock = new();
    private readonly ILogger? logger = null;
    private readonly string connectionString;

    #region DB Initialization and Connection

    /// <summary>
    /// Provide a database connection while handling locking (no return value).
    /// (SQLite file access is not thread safe.)
    /// </summary>
    private void UseConnection(System.Action<SqliteConnection> useConnection)
    {
        lock (dbLock)
        {
            using var connection = new SqliteConnection(connectionString);
            if (connection is null)
            {
                logger?.Error("Failed to open connection to the SQLite quest DB.");
            }
            else
            {
                connection.Open();
                useConnection(connection);
            }
        }
    }

    /// <summary>
    /// Provide a database connection while handling locking.
    /// (SQLite file access is not thread safe.)
    /// </summary>
    private T? UseConnection<T>(System.Func<SqliteConnection, T?> useConnection) where T : class?
    {
        lock (dbLock)
        {
            using var connection = new SqliteConnection(connectionString);
            if (connection is null)
            {
                logger?.Error("Failed to open connection to the SQLite quest DB.");
            }
            else
            {    
                connection.Open();
                return useConnection(connection);
            }

            return null;
        }
    }

    private VintageQuestingSQLiteDB(string connectionString, ILogger? logger)
    {
        this.logger = logger;
        this.connectionString = connectionString;

        UseConnection((connection) => {
            var cmd = connection.CreateCommand();
            cmd.CommandText = File.ReadAllText("./sql/initialize.sql");
            cmd.ExecuteNonQuery();
        });
    }

    public static VintageQuestingSQLiteDB Initialize(string dbFileName, ILogger? logger)
    {
        string connectionString = $"Data Source={dbFileName}";
        return new VintageQuestingSQLiteDB(connectionString, logger);
    }

    public static VintageQuestingSQLiteDB InitializeInMemoryDB(ILogger? logger)
    {
        return Initialize(":memory:", logger);
    }

    #endregion
    #region Interface Implementation

    public void SaveGroup(string groupId, string? nickname = null)
    {
        throw new System.NotImplementedException();
    }

    public string[] GetGroupUsers(string groupId)
    {
        throw new System.NotImplementedException();
    }

    public string? GetGroupNickname(string groupID)
    {
        throw new System.NotImplementedException();
    }

    public string? GetUserGroup(string userId)
    {
        throw new System.NotImplementedException();
    }

    public bool MoveUserToGroup(string userId, string groupId)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteGroup(string groupId)
    {
        throw new System.NotImplementedException();
    }

    public void SaveQuestProgress(QuestProgress progress)
    {
        throw new System.NotImplementedException();
    }

    public bool GetQuestProgress(ref QuestProgress progress)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteQuestProgress(string groupId, string questId)
    {
        throw new System.NotImplementedException();
    }

    #endregion
}
