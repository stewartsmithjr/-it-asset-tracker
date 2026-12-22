export interface Asset {
  assetId: number;
  assetTag: string;
  assetType: string;
  make: string;
  model: string;
  purchaseDate: string;
  condition: AssetCondition;
  assignedToEmployeeId: number;
  assignedToEmployeeName: string;
}
export enum AssetCondition {

  noIssue = 'noIssue',
  inRepair = 'inRepair',
  troubleshooting = 'troubleshooting',
  outOfService = 'outOfService'
}
