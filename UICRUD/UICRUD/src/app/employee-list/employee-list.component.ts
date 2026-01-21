import { Component } from '@angular/core';
import { EmployeeService } from '../Service/employee.service';



@Component({
  selector: 'app-employee-list',
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.css'
})
export class EmployeeListComponent {
  employee: any;
  constructor(private service: EmployeeService) {
    this.LoadEmployee();
  }
  ngoninit() {
    this.LoadEmployee();
   
  }
  LoadEmployee() {
    this.service.GetEmployee().subscribe(result => {
      this.employee = result;
    });
  }
  Ondelete(id: any) {
    if (confirm('Do you really want to delete?')) {
      this.service.DeleteEmployeeById(id).subscribe(result => {
       // this.employee = result;

        this.LoadEmployee();
        
      });
    }
  }
  
}
