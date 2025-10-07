using System.ComponentModel.DataAnnotations;


namespace CollTaskManagerApp.Models;

public enum ETaskStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2
}


public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Display(Name = "Assigned To")]
    public string? AssignedUserId { get; set; }

    public ETaskStatus Status { get; set; } = ETaskStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
