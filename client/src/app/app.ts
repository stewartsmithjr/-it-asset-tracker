import { Component, signal, inject, computed } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TicketService } from './services/ticket-service';
import { EmployeeService } from './services/employee-service';
import { TicketStatus } from './Models/ticket';
import { DatePipe } from '@angular/common';
import { readonly } from '@angular/forms/signals';
@Component({
  imports: [RouterOutlet, DatePipe],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');

}


