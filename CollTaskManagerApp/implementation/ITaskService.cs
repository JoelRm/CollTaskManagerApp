using CollTaskManagerApp.Models;
using CollTaskManagerApp.Services;
using CollTaskManagerApp.Services.Contracts;

namespace CollTaskManagerApp.implementation
{
    public interface ITaskService
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem? Get(Guid id);
        TaskItem Create(TaskInput input);
        bool Update(Guid id, TaskInput input);
        bool ChangeStatus(Guid id, ETaskStatus status);
        bool Delete(Guid id);
    }
}
