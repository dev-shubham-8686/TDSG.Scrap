import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResActionScrapDataChangeTrigger {
  Data: IScrapDataChangeTriggerResDto;
}

export interface IScrapDataChangeTriggerResDto {
  Result: boolean;
  ValidationMsg?: string | null;
}

export const actionScrapDataChangeTrigger = (data: any) => {
  return http
    .post(`${API_URL.ScrapDataChangeTrigger}`, data, {
      headers: {
        "Content-Type": "application/json",
      },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error occurred while saving data");
    });
};

export const useActionScrapDataChangeTrigger = () => {
  return useMutation<IResActionScrapDataChangeTrigger, null, any>({
    mutationFn: actionScrapDataChangeTrigger,
  });
};
