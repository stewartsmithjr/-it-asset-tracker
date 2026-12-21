import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-ticket-details',
  styleUrl: './ticket-details.css',
  templateUrl: './ticket-details.html',
})
export class TicketDetails {


  id = input();
};
