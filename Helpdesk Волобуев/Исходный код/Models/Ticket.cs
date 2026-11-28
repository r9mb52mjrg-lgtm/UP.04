namespace HelpDesk.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public int PriorityId { get; set; }
        public string Priority { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }
        public string Creator { get; set; }
        public int? AssignedTo { get; set; }
    }
}
