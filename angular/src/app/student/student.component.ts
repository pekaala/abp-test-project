import { Component, inject, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { DxDataGridModule, DxDataGridComponent } from 'devextreme-angular/ui/data-grid';
import { DTOStudent, DTODepartment } from '@proxy/services/dtos/models';
import { StudentService } from '@proxy/services/student.service';
import { DepartmentService } from '@proxy/services/department.service';
import { StudentSignalRService } from '@proxy/services/student-signalr.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-student',
  standalone: true,
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.scss'],
  imports: [CommonModule, DxDataGridModule],
})
export class StudentComponent implements OnInit, OnDestroy {
  @ViewChild('dataGrid', { static: false }) dataGrid!: DxDataGridComponent;

  students: DTOStudent[] = [];
  departments: DTODepartment[] = [];
  private subscriptions: Subscription[] = [];

  private readonly studentService = inject(StudentService);
  private readonly departmentService = inject(DepartmentService);
  private readonly signalRService = inject(StudentSignalRService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    this.loadDepartments();
    this.loadStudents();

    this.signalRService.startConnection();

    this.subscriptions.push(
      this.signalRService.studentCreated$.subscribe(student =>
        this.signalRUpdateStudentList(student),
      ),
      this.signalRService.studentUpdated$.subscribe(student =>
        this.signalRUpdateStudentList(student),
      ),
      this.signalRService.studentDeleted$.subscribe(id => this.signalRDeleteStudentFromList(id)),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.forEach(sub => sub.unsubscribe());
  }

  loadDepartments() {
    this.departmentService.getList().subscribe(res => (this.departments = res));
  }

  loadStudents() {
    this.studentService.getList().subscribe(res => {
      this.students = [...res];
      this.refreshGrid();
    });
  }

  refreshGrid() {
    setTimeout(() => {
      if (this.dataGrid?.instance) this.dataGrid.instance.refresh();
    }, 0);
  }

  onRowInserting(e: any) {
    e.cancel = true;
    e.data.departmentId = e.data.departmentId || null;

    this.studentService.create(e.data).subscribe({
      next: student => {
        this.loadStudents();
        if (this.dataGrid?.instance) this.dataGrid.instance.cancelEditData();
      },
      error: err => console.error(err),
    });
  }

  onRowUpdating(e: any) {
    e.cancel = true;
    const updatedData = { ...e.oldData, ...e.newData };

    this.studentService.update(e.key, updatedData).subscribe({
      next: student => {
        const dep = this.departments.find(d => d.id === student.departmentId);
        student.departmentName = dep ? dep.name : student.departmentName;

        const index = this.students.findIndex(s => s.id === student.id);
        if (index !== -1) this.students[index] = student;
        this.students = [...this.students];
        if (this.dataGrid?.instance) this.dataGrid.instance.cancelEditData();
      },
      error: err => console.error(err),
    });
  }

  onRowRemoving(e: any) {
    e.cancel = true;
    this.studentService.delete(e.key).subscribe({
      next: () => {},
      error: err => console.error(err),
    });
  }

  goToDepartments(): void {
    this.router.navigate(['/departments']);
  }

  private signalRUpdateStudentList(student: DTOStudent) {
    const index = this.students.findIndex(s => s.id === student.id);

    const dep = this.departments.find(d => d.id === student.departmentId);
    student.departmentName = dep ? dep.name : '';

    if (index === -1) {
      this.students = [...this.students, student];
    } else {
      this.students[index] = student;
      this.students = [...this.students];
    }
    this.refreshGrid();
  }

  private signalRDeleteStudentFromList(id: string) {
    this.students = this.students.filter(s => s.id !== id);
    this.refreshGrid();
  }
}
