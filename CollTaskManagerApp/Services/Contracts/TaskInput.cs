using System.ComponentModel.DataAnnotations;

namespace CollTaskManagerApp.Services.Contracts
{
    public class TaskInput
    {
        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public string? AssignedUserId { get; set; }
    }
}
