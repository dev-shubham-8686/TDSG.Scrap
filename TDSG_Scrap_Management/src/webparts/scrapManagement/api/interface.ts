export interface IUser {
  employeeId: number;
  employeeName: string;
  roleCode: string;
  email: string;
  employeeDepartment: string;
  employeeDivision: string;
  token: string;
  departmentId: number;
  divisionId: number;
  isAdmin: boolean;
  isFromIGTeam: boolean;
}
