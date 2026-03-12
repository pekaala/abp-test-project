import { Injectable, inject } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { DTOStudent } from '@proxy/services/dtos/models';
import { ToasterService } from '@abp/ng.theme.shared';

@Injectable({
  providedIn: 'root',
})
export class StudentSignalRService {
  private hubConnection!: signalR.HubConnection;
  private studentCreatedSource = new Subject<DTOStudent>();
  private studentUpdatedSource = new Subject<DTOStudent>();
  private studentDeletedSource = new Subject<string>();

  readonly toasterService = inject(ToasterService);

  studentCreated$ = this.studentCreatedSource.asObservable();
  studentUpdated$ = this.studentUpdatedSource.asObservable();
  studentDeleted$ = this.studentDeletedSource.asObservable();

  constructor() {}

  public startConnection(): void {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:44399/studenthub')
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('SignalR connected');
        this.registerEvents();
      })
      .catch(err => console.error('SignalR connection error: ', err));
  }

  private registerEvents(): void {
    this.hubConnection.on('StudentCreated', (student: DTOStudent) => {
      this.toasterService.success(`${student.firstName} created successfully`);
      this.studentCreatedSource.next(student);
    });

    this.hubConnection.on('StudentUpdated', (student: DTOStudent) => {
      this.toasterService.info(`${student.firstName} updated successfully`);
      this.studentUpdatedSource.next(student);
    });

    this.hubConnection.on('StudentDeleted', (student: DTOStudent) => {
      this.toasterService.warn(`${student.firstName} deleted successfully`);
      this.studentDeletedSource.next(student.id);
    });
  }
}
