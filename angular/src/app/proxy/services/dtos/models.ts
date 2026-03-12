
export interface DTODepartment {
  id?: string;
  name?: string;
  capacity?: number;
}

export interface DTOStudent {
  id?: string;
  firstName?: string;
  lastName?: string;
  identityNumber?: string;
  city?: string;
  district?: string;
  departmentId?: string;
  departmentName?: string;
}

export interface TodoItemDto {
  id?: string;
  text?: string;
}
