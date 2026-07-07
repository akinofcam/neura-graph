// Scheduler service interface
namespace NeuraGraph.Scheduler
{
    public interface ISchedulerService
    {
        Task ScheduleTask(string jobName, Func<Task> job, string cronExpression);
        Task ScheduleMemoryProcessing();
        Task ScheduleEmbeddingUpdates();
        Task ScheduleGraphAnalysis();
        Task ScheduleCleanup();
    }
}
