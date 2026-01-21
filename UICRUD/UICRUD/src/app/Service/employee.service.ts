import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {

  url = 'http://localhost:8000/api/Employee';
   

  constructor(private http: HttpClient) { }
  GetEmployee() {
    return this.http.get(this.url);
  }
  GetEmployeeById(id: any) {
    return this.http.get(this.url + "/" + id);
  }
  SaveEmployees(inputData: any) {
    if (inputData.employeeId && inputData.employeeId > 0) {
      return this.http.put(this.url + "/" + inputData.employeeId, inputData);
    }
    else {
      return this.http.post(this.url, inputData);
    }
  }
  DeleteEmployeeById(id: any) {
    return this.http.delete(this.url + "/" + id);
  }
 
}
