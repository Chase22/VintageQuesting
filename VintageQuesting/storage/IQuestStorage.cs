using VintageQuesting.api;

namespace VintageQuesting.storage;

public interface IQuestStorage
{
    #region User Groups

    /// <summary>
    /// Create a group or update its nickname.
    /// </summary>
    /// <param name="groupId">The group ID.</param>
    /// <param name="nickname">
    /// The optional display name.
    /// If no nickname is given, the group ID may be used instead.
    /// </param>
    void SaveGroup(string groupId, string? nickname = null);

    /// <summary>
    /// Get a list of users that are members of a group.
    /// </summary>
    /// <param name="groupId">The group ID.</param>
    /// <returns>A list of usernames which may be empty.</returns>
    string[] GetGroupUsers(string groupId);

    /// <summary>
    /// Get the nickname of a group.
    /// </summary>
    /// <param name="groupID">The group ID.</param>
    /// <returns>
    /// The nickname string, or NULL if a nickname has not been defined.
    /// </returns>
    string? GetGroupNickname(string groupID);

    /// <summary>
    /// Get the ID of a user's group.
    /// </summary>
    /// <param name="userId">The user's username.</param>
    /// <returns>
    /// The ID of the group the user is a member of,
    /// or NULL if the user is not a member of a group.
    /// </returns>
    string? GetUserGroup(string userId);

    /// <summary>
    /// Move a user to a group.
    /// </summary>
    /// <param name="userId">The user's username.</param>
    /// <param name="groupId">The group ID.</param>
    /// <returns>
    /// True if the group existed and the move succeded, false otherwise.
    /// </returns>
    bool MoveUserToGroup(string userId, string groupId);

    /// <summary>
    /// Delete a group, removing all associated members
    /// and quest progress from the database.
    /// </summary>
    /// <param name="groupId">The group ID.</param>
    void DeleteGroup(string groupId);

    #endregion
    #region Quest Task Progress

    /// <summary>
    /// Create or update the set of task data for the given quest,
    /// using the provided progress object.
    /// </summary>
    /// <param name="progress">The progress data to save.</param>
    void SaveQuestProgress(QuestProgress progress);

    /// <summary>
    /// Read quest progress from the database, if it exists.
    /// </summary>
    /// <param name="progress">The progress struct to fill.</param>
    /// <returns>
    /// True if task data existed in the database, false otherwise.
    /// </returns>
    bool GetQuestProgress(ref QuestProgress progress);

    /// <summary>
    /// Remove a group's progress for a quest from the database.
    /// </summary>
    /// <param name="groupId">The group ID.</param>
    /// <param name="questId">The quest ID.</param>
    void DeleteQuestProgress(string groupId, string questId);

    #endregion
}
