export interface Ticket {
  ticketId: number;
  ticketNumber: string;
  ticketTitle: string;
  ticketDescription: string;
  ticketStatus: TicketStatus;
  createdDate: string;
  linkedAssetId: number;
  submittedById: number;
  assignedToTechId?: number;

}

export enum TicketStatus {
  open = 'open',
  inProgress = 'inProgress',
  resolved = 'resolved'
}
