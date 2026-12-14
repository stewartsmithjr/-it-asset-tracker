export interface Asset {
  assetId: number;
  assetTag: string;
  assetType: string;
  make: string;
  model: string;
  purchaseDate: string;

}
export enum AssetCondition {

  noIssue = 'noIssue',
  inRepair = 'inRepair',
  troubleshooting = 'troubleshooting',
  outOfService = 'outOfService'
}
