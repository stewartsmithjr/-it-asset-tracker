export interface Employee {

  employeeId: number;
  name: string;
  email: string;
  department: string;
  role: Role;

}
export enum Role {
  employee = 'employee',
  technician = 'technician',
  manager = 'manager'
}
