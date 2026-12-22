import { Component, signal, inject, computed } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { TicketService } from './services/ticket-service';
import { EmployeeService } from './services/employee-service';
import { TicketStatus } from './Models/ticket';
import { DatePipe } from '@angular/common';
import { readonly } from '@angular/forms/signals';
import { Role } from './Models/employee';
import { RoleService } from './services/role-service';
@Component({
  imports: [RouterOutlet, DatePipe, RouterLink],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');

  readonly roles = Object.values(Role);

  roleService = inject(RoleService);


  updateRoleSignal(event: Event): void {
    const selectedEvent = event.target as HTMLSelectElement;

    this.roleService.roleSignal.set(selectedEvent.value as Role);
  }
}


