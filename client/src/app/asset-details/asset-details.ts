import { Component, inject,input} from '@angular/core';
import {httpResource} from '@angular/common/http';
import {Asset, AssetCondition} from '../Models/asset';
import { DatePipe } from '@angular/common';
import { Ticket,TicketStatus } from '../Models/ticket';
import { RouterLink, RouterOutlet } from '@angular/router'

@Component({
  imports: [DatePipe,RouterLink, RouterOutlet],
  selector: 'app-asset-details',
  styleUrl: './asset-details.css',
  templateUrl: './asset-details.html',
})
export class AssetDetails {

  tag = input<string>();

  readonly ticketStatusLookup: Record<TicketStatus, string> = {

    open: 'Open',

    inProgress: 'In Progress',

    resolved: 'Resolved '

  }
  assetDetail = httpResource<Asset>(() => {

    return `/api/assets/tag/${this.tag()}`;

  });

  assetTickets = httpResource<Ticket[]>(() => {

    return `/api/assets/${this.tag()}/tickets`;
  });


  readonly conditionLookup: Record<AssetCondition, string> = {

    noIssue: 'No Issue',

    inRepair: 'In Repair',
    troubleshooting: 'Troubleshooting',

    outOfService: 'Out Of Service '

  }


}
