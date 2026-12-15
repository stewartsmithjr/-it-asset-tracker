import { Component, signal, inject, computed } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TicketService } from './services/ticket-service';
import { EmployeeService } from './services/employee-service';
@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');
  ticketService = inject(TicketService);
  employeeService = inject(EmployeeService);

  
  technicians = this.employeeService.technicians.value;

}
