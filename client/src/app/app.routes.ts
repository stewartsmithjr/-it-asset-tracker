import { Routes } from '@angular/router';
import { TicketQueue } from './ticket-queue/ticket-queue';
import { TicketDetails } from './ticket-details/ticket-details';
import { AssetDetails } from './asset-details/asset-details';
export const routes: Routes =
  [{
    path: '',
    component: TicketQueue
    },

   {
      path: 'tickets/:id',
      component: TicketDetails

   },
   {
     path: 'assets/:tag',
     component: AssetDetails
      
   }];
