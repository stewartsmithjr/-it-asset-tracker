import { Service , WritableSignal,signal} from '@angular/core';
import { Role } from '../Models/employee';


@Service()
export class RoleService {

  roleSignal = signal<Role>(Role.technician);

}
