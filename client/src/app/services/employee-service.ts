import { httpResource } from '@angular/common/http';
import { Service } from '@angular/core';
import { Employee } from '../Models/employee';

@Service()
export class EmployeeService {

  technicians = httpResource<Employee[]>(() => '/api/employees/role/technician');

}

class RoleFilter {



}
