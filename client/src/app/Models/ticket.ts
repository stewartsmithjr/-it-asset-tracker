export interface Ticket {
  ticketId: number;
  ticketNumber: string;
  ticketTitle: string;
  ticketDescription: string;
  ticketStatus: TicketStatus;
  createdDate: string;
  linkedAssetId: number;
  linkedAssetTag: string;
  submittedById: number;
  assignedToTechId?: number;
  assignedToTechName?: string;

}

export enum TicketStatus {
  open = 'open',
  inProgress = 'inProgress',
  resolved = 'resolved'
}
