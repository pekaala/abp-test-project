import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { DTODepartment } from '@proxy/services/dtos/models';
import { DepartmentService } from '@proxy/services/department.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-department',
  templateUrl: './department.component.html',
  styleUrls: ['./department.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule],
})
export class DepartmentComponent implements OnInit {
  [x: string]: any;
  departmentItems: DTODepartment[] = [];
  departmentInputModel: DTODepartment = { name: '', capacity: null };

  constructor(private router: Router) {}
  readonly departmentService: DepartmentService = inject(DepartmentService);
  readonly toasterService = inject(ToasterService);

  ngOnInit(): void {
    this.departmentService.getList().subscribe(response => {
      this.departmentItems = response;
    });
  }

  create(): void {
    if (!this.departmentInputModel.name || this.departmentInputModel.capacity == null) return;

    this.departmentService.create(this.departmentInputModel).subscribe(result => {
      this.departmentItems.push(result);
      this.departmentInputModel = { name: '', capacity: null };
    });
  }

  delete(id: string): void {
    if (!id) return;
    this.departmentService.delete(id).subscribe(() => {
      this.departmentItems = this.departmentItems.filter(item => item.id !== id);
      this.toasterService.info('Deleted the Department');
    });
  }

  goToStudents(): void {
    this.router.navigate(['/students']);
  }
}
