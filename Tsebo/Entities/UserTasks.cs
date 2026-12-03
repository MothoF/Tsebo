using System.Diagnostics.CodeAnalysis;
using Tsebo.DTOs;

namespace Tsebo.Entities
{
    public class UserTasks
    {
        public required String Username { get; set; }
        public Users? User { get; set; }
        public required String ConceptCode { get; set; }
        public Concepts? Concept { get; set; }
        public DateOnly? Deadline { get; set; }
        public String? Status { get; set; }
        public String? Priority { get; set; }
        [SetsRequiredMembers]
        public UserTasks(string username, Users? user, string conceptCode, Concepts? concept, DateOnly? deadline, string? status, string? priority)
        {
            Username = username;
            User = user;
            ConceptCode = conceptCode;
            Concept = concept;
            Deadline = deadline;
            Status = status;
            Priority = priority;
        }

        public UserTasks() { }
        public UserTaskResponse ToResponse() {
            return new UserTaskResponse(this.Username, this.Concept?.ConceptName, this.Concept?.Topic?.TopicName, this.Deadline, this.Status, this.Priority);
        }
    }
}
