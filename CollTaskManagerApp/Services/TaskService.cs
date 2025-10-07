
using CollTaskManagerApp.implementation;
using CollTaskManagerApp.Models;
using CollTaskManagerApp.Services.Contracts;
using System.Collections.Concurrent;

namespace CollTaskManagerApp.Services;

public record User(string Id, string Name);

public class UsersCatalog
{
    public List<User> Users { get; } = new()
    {
        new("ana", "Ana"),
        new("luis", "Luis"),
        new("mery", "Mery"),
        new("carlos", "Carlos"),
    };
}


public class InMemoryTaskService : ITaskService
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _store = new();

    public InMemoryTaskService()
    {
        Create(new TaskInput { Title = "Preparar reunión de sprint", Description = "Definir backlog", DueDate = DateTime.UtcNow.AddDays(2), AssignedUserId = "ana" });
        var t2 = Create(new TaskInput { Title = "Revisar PR #42", DueDate = DateTime.UtcNow.AddDays(1), AssignedUserId = "luis" });
        ChangeStatus(t2.Id, ETaskStatus.InProgress);
        var t3 = Create(new TaskInput { Title = "Actualizar documentación", Description = "README + Wiki", AssignedUserId = "mery" });
        ChangeStatus(t3.Id, ETaskStatus.Completed);
    }

    public TaskItem Create(TaskInput input)
    {
        var item = new TaskItem
        {
            Title = input.Title,
            Description = input.Description,
            DueDate = input.DueDate,
            AssignedUserId = input.AssignedUserId,
            Status = ETaskStatus.Pending
        };
        _store[item.Id] = item;
        return item;
    }

    public bool Delete(Guid id) => _store.TryRemove(id, out _);

    public TaskItem? Get(Guid id) => _store.TryGetValue(id, out var item) ? item : null;

    public IEnumerable<TaskItem> GetAll() => _store.Values.OrderByDescending(t => t.CreatedAt);

    public bool Update(Guid id, TaskInput input)
    {
        if (!_store.TryGetValue(id, out var existing)) return false;
        existing.Title = input.Title;
        existing.Description = input.Description;
        existing.DueDate = input.DueDate?.Date;
        existing.AssignedUserId = input.AssignedUserId;
        return true;
    }

    public bool ChangeStatus(Guid id, ETaskStatus status)
    {
        if (!_store.TryGetValue(id, out var existing)) return false;
        existing.Status = status;
        return true;
    }
}
