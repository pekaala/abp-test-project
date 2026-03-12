import { Injectable } from '@angular/core';

export interface Student {
  Id: string;
  FirstName: string;
  LastName: string;
  IdentityNumber: string;
  City: string;
  District: String;
  DepartmentId: string;
}

const students: Student[] = [
  {
    Id: '1',
    FirstName: 'Ali',
    LastName: 'Velioglu',
    IdentityNumber: '123456789',
    City: 'İstanbul',
    District: 'Üsküdar',
    DepartmentId: ' Bilgisayar mühendisliği',
  },
  {
    Id: '2',
    FirstName: 'Bahattin',
    LastName: 'Köroğlu',
    IdentityNumber: '987456133',
    City: 'İstanbul',
    District: 'Ümraniye',
    DepartmentId: ' Bilgisayar mühendisliği',
  },
];

@Injectable()
export class Service {
  getStudents(): Student[] {
    return students;
  }
}
