import { Service } from '@angular/core';
import { Ticket } from '../Models/ticket';
import { Asset } from '../Models/asset';
import { Employee } from '../Models/employee';
import { httpResource, HttpResourceFn } from '@angular/common/http'; 

@Service()
export class TicketService {
  tickets = httpResource<Ticket[]>(() => '/api/tickets');
}
