using System.Diagnostics.CodeAnalysis;
using Tsebo.DTOs;

namespace Tsebo.Entities
{
    public class UserTasks
    {
        public required int UserId { get; set; }
        public Users? User { get; set; }
        public required String ConceptCode { get; set; }
        public Concepts? Concept { get; set; }
        public DateOnly? Deadline { get; set; }
        public String? Status { get; set; }
        public String? Priority { get; set; }
        [SetsRequiredMembers]
        public UserTasks(int userId, Users? user, string conceptCode, Concepts? concept, DateOnly? deadline, string? status, string? priority)
        {
            UserId = userId;
            User = user;
            ConceptCode = conceptCode;
            Concept = concept;
            Deadline = deadline;
            Status = status;
            Priority = priority;
        }

        public UserTasks() { }
        public UserTaskResponse ToResponse() {
            return new UserTaskResponse(User.UserName, Concept?.ConceptName, Concept?.Topic?.TopicName, Deadline, Status, Priority);
        }
    }
}
