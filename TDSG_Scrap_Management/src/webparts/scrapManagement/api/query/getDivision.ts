import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetDivision{
  Data: IGetDivision[]
}

export interface IGetDivision {
  DivisionID : string
  Name?: string | null
}

export const getDivision = () => {
  return http
    .get(`${API_URL.GetDivision}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetDivision = () => {
  return useMutation<IResGetDivision>({
    mutationFn: getDivision,
  });
};
