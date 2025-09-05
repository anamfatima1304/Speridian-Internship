import { Component, OnInit } from '@angular/core';
import { Department } from '../Interfaces/Department.interface';
import { CommonModule } from '@angular/common';
import { DepartmentService } from '../../Data/departments.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-departments',
  imports: [CommonModule],
  templateUrl: './departments.html',
  styleUrl: './departments.css',
})
export class Departments implements OnInit {
  
  departmentList: Department[] = [];
  constructor(private departmentServuce: DepartmentService, private router: Router){}

  ngOnInit(): void {
    // Get doctors from service
    this.departmentList = this.departmentServuce.departments;
  }

  onDepartmentClick(department: Department) {
    this.router.navigate(['/doctors'], { queryParams: { department: department.name } });
  }

  getTotalSpecialists(): number {
    return this.departmentList.reduce((total, dept) => total + dept.specialists, 0);
  }
  
}