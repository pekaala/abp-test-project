import type { DTOStudent } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class StudentService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  create = (input: DTOStudent, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DTOStudent>({
      method: 'POST',
      url: '/api/app/student',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/student/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, DTOStudent[]>({
      method: 'GET',
      url: '/api/app/student',
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: DTOStudent, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DTOStudent>({
      method: 'PUT',
      url: `/api/app/student/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });
}