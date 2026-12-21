import { DatePipe } from '@angular/common';
import { Component, signal, inject, computed } from '@angular/core';
import { TicketService } from '../services/ticket-service';
import { TicketStatus } from '../Models/ticket';
import { RouterLink, RouterOutlet } from '@angular/router';


@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-ticket-queue',
  styleUrl: './ticket-queue.css',
  templateUrl: './ticket-queue.html',
})
export class TicketQueue {
  ticketService = inject(TicketService);

  readonly ticketStatusLookup: Record<TicketStatus, string> = {

    open: 'Open',

    inProgress: 'In Progress',

    resolved: 'Resolved '

  }


  ticketStatusHandler(event: Event): void {

    const selectedEvent = event.target as HTMLSelectElement;
    if (selectedEvent.value == 'all') {
      console.log(`The user pressed: ${selectedEvent.value}`);

      this.ticketService.filterSignal.set(null);
    }
    else if (selectedEvent.value == 'open') {
      console.log(`The user pressed: ${selectedEvent.value}`);

      this.ticketService.filterSignal.set(TicketStatus.open);
    }

    else if (selectedEvent.value == 'inProgress') {
      console.log(`The user pressed: ${selectedEvent.value}`);
      this.ticketService.filterSignal.set(TicketStatus.inProgress);

    }
    else if (selectedEvent.value == 'resolved') {
      console.log(`The user pressed: ${selectedEvent.value}`);
      this.ticketService.filterSignal.set(TicketStatus.resolved);
    }

  }


}



