namespace ItAssetTracker.Api.Models
{
    public class Ticket
    {
        public int ticketId { get; set; }
        public string ticketNumber { get; set; }
        //form T-001
        public string ticketTitle { get; set; }
        public string ticketDescription { get; set; }
        public TicketStatus ticketStatus { get; set; }

        public DateTime createdDate { get; set; } 
        public Asset linkedAsset { get; set; }
        public Employee submittedBy { get; set; }
        public Employee? assignedTo { get; set; }

      

        public Ticket(string ticketNumber, string ticketTitle, string ticketDescription, TicketStatus ticketStatus, DateTime createdDate, Asset linkedAsset, Employee submittedBy, Employee assignedTo)
        {
            this.ticketNumber = ticketNumber;
            this.ticketTitle = ticketTitle;
            this.ticketDescription = ticketDescription;
            this.ticketStatus = ticketStatus;
            this.createdDate = createdDate;
            this.linkedAsset = linkedAsset;
            this.submittedBy = submittedBy;
            this.assignedTo = assignedTo;
        }

       
       public Ticket()
        {
            // Parameterless constructor for EF Core
        }
    }
}
