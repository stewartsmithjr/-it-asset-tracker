import { Component, inject, input } from '@angular/core';
import { TicketService } from '../services/ticket-service';
import { httpResource, HttpResourceFn } from '@angular/common/http';
import { TicketStatus } from '../Models/ticket';
import { Ticket } from '../Models/ticket'
import { DatePipe } from '@angular/common';
@Component({
  imports: [DatePipe],
  selector: 'app-ticket-details',
  styleUrl: './ticket-details.css',
  templateUrl: './ticket-details.html',
})
export class TicketDetails {


  id = input();

  ticketService = inject(TicketService);

  readonly ticketStatusLookup: Record<TicketStatus, string> = {

    open: 'Open',

    inProgress: 'In Progress',

    resolved: 'Resolved '

  }

  ticketDetail = httpResource<Ticket>(() => {

   
      return `/api/tickets/${(this.id)()}`;
    
  });
};
