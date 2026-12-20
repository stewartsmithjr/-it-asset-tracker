import { Component, signal, inject, computed } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TicketService } from './services/ticket-service';
import { EmployeeService } from './services/employee-service';
import { TicketStatus } from './Models/ticket';
@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');
  ticketService = inject(TicketService);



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
