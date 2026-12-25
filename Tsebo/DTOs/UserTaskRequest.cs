using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Tsebo.Entities;

namespace Tsebo.DTOs
{
    public record UserTaskRequest
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public string ConceptCode { get; set; }
        public DateOnly? Deadline { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }

        [SetsRequiredMembers]
        public UserTaskRequest(int userId, string conceptCode, DateOnly? deadline, string? status, string? priority)
        {
            UserId = userId;
            ConceptCode = conceptCode;
            Deadline = deadline;
            Status = status;
            Priority = priority;
        }

        public UserTasks ToEntity()
        {
            return new UserTasks(UserId, null, ConceptCode, null, Deadline, Status, Priority);
        }
    }
}
