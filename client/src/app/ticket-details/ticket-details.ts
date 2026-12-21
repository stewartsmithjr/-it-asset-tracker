import { Component, inject, input } from '@angular/core';
import { TicketService } from '../services/ticket-service';
import { HttpClient, HttpParams, httpResource, HttpResourceFn } from '@angular/common/http';
import { TicketStatus } from '../Models/ticket';
import { Ticket } from '../Models/ticket'
import { DatePipe } from '@angular/common';
import { EmployeeService } from '../services/employee-service';
import { RouterLink, RouterOutlet } from '@angular/router';
@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-ticket-details',
  styleUrl: './ticket-details.css',
  templateUrl: './ticket-details.html',
})
export class TicketDetails {


  id = input();

  ticketService = inject(TicketService);

  employeeService = inject(EmployeeService);
  readonly ticketStatusLookup: Record<TicketStatus, string> = {

    open: 'Open',

    inProgress: 'In Progress',

    resolved: 'Resolved '

  }

  ticketDetail = httpResource<Ticket>(() => {

   
      return `/api/tickets/${(this.id)()}`;
    
  });



  httpClient = inject(HttpClient);

  updateStatus(event: Event): void {

    const selectedEvent = event.target as HTMLSelectElement;
   
    console.log(`The user pressed: ${selectedEvent.value}`);

    this.httpClient.patch(`/api/tickets/${(this.id)()}/status`, { 'ticketStatus': selectedEvent.value }).subscribe(() =>
    {
      console.log('Updated TicketStatus:', selectedEvent.value)

      this.ticketDetail.reload();

      this.ticketService.tickets.reload();
    });

  
  }

  updateTechnician(event: Event): void {

    const selectedTech = event.target as HTMLSelectElement;
    console.log(`The user pressed: ${selectedTech.value}`);

    if (selectedTech.value == "unassigned") {
      this.httpClient.patch(`/api/tickets/${(this.id)()}/technician`, { 'assignedToTechId': null }).subscribe(() =>
      {
        console.log('AssignedTech:', selectedTech.value)
        this.ticketDetail.reload();

        this.ticketService.tickets.reload();

      });

     
    }
    else {
      this.httpClient.patch(`/api/tickets/${(this.id)()}/technician`, { 'assignedToTechId': selectedTech.value }).subscribe(() =>
      {
        console.log('AssignedTech:', selectedTech.value)

        this.ticketDetail.reload();

        this.ticketService.tickets.reload();
      });

      
    }

    

  };

 

};
