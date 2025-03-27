import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetDepartment{
  Data: IGetDepartment[]
}

export interface IGetDepartment {
  DepartmentID : string
  Name?: string | null
  DivisionID?: string | null
}

export const getDepartment = () => {
  return http
    .get(`${API_URL.GetDepartment}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetDepartment = () => {
  return useMutation<IResGetDepartment>({
    mutationFn: getDepartment,
  });
};
