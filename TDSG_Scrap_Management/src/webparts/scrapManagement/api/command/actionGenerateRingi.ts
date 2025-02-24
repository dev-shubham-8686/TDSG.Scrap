import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqActionGenerateRingi {
  ScrapIds: number[];
  Purpose?: string | null;
}

export interface IResActionGenerateRingi {
  Data: boolean;
}

export const actionGenerateRingi = (data: IReqActionGenerateRingi) => {
  return http
    .post(`${API_URL.GenerateRingi}`, data, {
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

export const useActionGenerateRingi = () => {
  return useMutation<IResActionGenerateRingi, null, IReqActionGenerateRingi>({
    mutationFn: actionGenerateRingi,
  });
};
