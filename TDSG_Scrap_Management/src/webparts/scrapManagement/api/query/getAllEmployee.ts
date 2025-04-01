import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetAllEmployee {
  Data: IGetAllEmployee[];
}

export interface IGetAllEmployee {
  EmployeeID: number;
  EmployeeName?: string | null;
  Email?: string | null;
  EmployeeCode?: string | null;
}

export const getAllEmployee = () => {
  return http
    .get(`${API_URL.GetAllEmployee}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetAllEmployee = () => {
  return useMutation<IResGetAllEmployee>({
    mutationFn: getAllEmployee,
  });
};
