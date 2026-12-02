using System.ComponentModel.DataAnnotations;

namespace Tsebo.DTOs
{
    public record UserTaskResponse
    {
        public string Username { get; set; }
        public string ConceptName { get; set; }
        public string? TopicName { get; set; }
        public DateOnly? Deadline { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }

        public UserTaskResponse(string Username, string ConceptName, string? TopicName, DateOnly? Deadline, string? Status, string? Priority)
        {
            this.Username = Username;
            this.ConceptName = ConceptName;
            this.TopicName = TopicName;
            this.Deadline = Deadline;
            this.Status = Status;
            this.Priority = Priority;
        }

    }
}
