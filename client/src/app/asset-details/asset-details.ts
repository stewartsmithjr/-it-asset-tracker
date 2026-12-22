import { Component, inject,input} from '@angular/core';
import {httpResource} from '@angular/common/http';
import {Asset} from '../Models/asset';
import {DatePipe} from '@angular/common';
@Component({
  imports: [],
  selector: 'app-asset-details',
  styleUrl: './asset-details.css',
  templateUrl: './asset-details.html',
})
export class AssetDetails {

tag = input<string>();

assetDetail = httpResource<Asset>(()=> {

  return `/api/assets/${this.tag()}`;

});


}
