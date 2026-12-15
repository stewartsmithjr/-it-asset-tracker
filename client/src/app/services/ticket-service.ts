import { Service,WritableSignal,inject,signal } from '@angular/core';
import { Ticket, TicketStatus } from '../Models/ticket';
import { Asset } from '../Models/asset';
import { Employee } from '../Models/employee';
import { httpResource, HttpResourceFn } from '@angular/common/http';
import { EmployeeService } from './employee-service';

@Service()
export class TicketService {
 

 
  filterSignal = signal<TicketStatus|null>(null);


  tickets = httpResource<Ticket[]>(() => {

    if(this.filterSignal() == null ){

      return "/api/tickets";
    }

    else {
      return `/api/tickets/status/${(this.filterSignal)()}`;
    }

  });
}


