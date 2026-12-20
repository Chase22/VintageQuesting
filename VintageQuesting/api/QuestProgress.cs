namespace VintageQuesting.api;

public class QuestProgress
{
    public readonly QuestDefinition definition;
    public readonly string groupId;

    public TaskBase?[] taskProgress = [];

    public QuestProgress(QuestDefinition definition, string groupId)
    {
        this.definition = definition;
        this.groupId = groupId;

        // Copy tasks, retaining null tasks
        int numTasks = definition.Tasks.Count;
        this.taskProgress = new TaskBase[numTasks];

        for (int ix = 0; ix < numTasks; ix++)
        {
            var taskRef = definition.Tasks[ix];
            this.taskProgress[ix] = taskRef?.Copy();
        }
    }
}
