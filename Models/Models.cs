using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskManagmentSystem.Models
{
    public enum TaskItemStatus
    {
        Todo,
        InProgress,
        Completed,
        Delayed
    }

    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name is too long")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        public List<TaskItem> Tasks { get; set; } = new();
    }

    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title is too long")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        public int? AssignedEmployeeId { get; set; }
        public Employee? AssignedEmployee { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Due Date is required")]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7);

        public DateTime? CompletedDate { get; set; }

        public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;

        public string? DelayReason { get; set; }

        public int? DelayDurationDays { get; set; }
    }
}
