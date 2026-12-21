namespace ItAssetTracker.Api.Models
{
    public class TicketDTO
    {
        public int ticketId { get; set; }
        public string ticketNumber { get; set; }
        //form T-001
        public string ticketTitle { get; set; }
        public string ticketDescription { get; set; }
        public TicketStatus? ticketStatus { get; set; }

        public DateTime createdDate { get; set; }
        public int linkedAssetId { get; set; }

        public string linkedAssetTag { get; set; }
        public int submittedById { get; set; }

        public string submittedByName { get; set; }
        public int? assignedToTechId { get; set; }

        public string? assignedToTechName { get; set; }
    }
}
