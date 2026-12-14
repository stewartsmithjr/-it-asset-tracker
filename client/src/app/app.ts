import { Component, signal, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TicketService } from './services/ticket-service';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');
  ticketService = inject(TicketService);
}
