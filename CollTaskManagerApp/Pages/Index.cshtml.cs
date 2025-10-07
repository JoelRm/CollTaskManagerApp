using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CollTaskManagerApp.Models;
using CollTaskManagerApp.Services;
using CollTaskManagerApp.implementation;
using CollTaskManagerApp.Services.Contracts;
namespace CollTaskManagerApp.Pages;

public class IndexModel : PageModel
{
    private readonly ITaskService _tasks;
    private readonly UsersCatalog _users;

    public IndexModel(ITaskService tasks, UsersCatalog users)
    {
        _tasks = tasks;
        _users = users;
    }

    public void OnGet() { }

    public IActionResult OnGetUsers()
        => new JsonResult(_users.Users);

    public IActionResult OnGetTasks(string? assignee = null)
    {
        var data = _tasks.GetAll();
        if (!string.IsNullOrWhiteSpace(assignee))
            data = data.Where(t => t.AssignedUserId == assignee);
        return new JsonResult(data);
    }

    public IActionResult OnPostCreate([FromBody] TaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = _tasks.Create(new TaskInput
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate?.Date,
            AssignedUserId = dto.AssignedUserId
        });
        return new JsonResult(created);
    }

    public IActionResult OnPostUpdate(Guid id, [FromBody] TaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ok = _tasks.Update(id, new TaskInput
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate?.Date,
            AssignedUserId = dto.AssignedUserId
        });
        return ok ? OnGetTasks() : NotFound();
    }

    public IActionResult OnPostStatus(Guid id, [FromBody] StatusDto dto)
    {
        var ok = _tasks.ChangeStatus(id, dto.Status);
        return ok ? OnGetTasks() : NotFound();
    }

    public IActionResult OnPostDelete(Guid id)
    {
        var ok = _tasks.Delete(id);
        return ok ? OnGetTasks() : NotFound();
    }
}
