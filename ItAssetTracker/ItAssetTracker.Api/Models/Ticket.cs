namespace ItAssetTracker.Api.Models
{
    public class Ticket
    {
        string ticketNumber;
        string ticketTitle;
        string ticketDescription;
        TicketStatus ticketStatus;

        string createdDate;
        string linkedAssetTag;
        string submittedBy;
        string assignedTo;


        public Ticket(string ticketNumber, string ticketTitle, string ticketDescription, TicketStatus ticketStatus, string createdDate, string linkedAssetTag, string submittedBy, string assignedTo)
        {
            this.ticketNumber = ticketNumber;
            this.ticketTitle = ticketTitle;
            this.ticketDescription = ticketDescription;
            this.ticketStatus = ticketStatus;
            this.createdDate = createdDate;
            this.linkedAssetTag = linkedAssetTag;
            this.submittedBy = submittedBy;
            this.assignedTo = assignedTo;
        }
    }
}
