import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqActionInsertDelegate {
  FormId: string;
  UserId?: string | null;
  ActiveUserId?: string | null;
  DelegateUserId?: string | null;
  Comments?: string | null;
}

export interface IResActionInsertDelegate {
  Data: boolean;
}

export const actionInsertDelegate = (data: IReqActionInsertDelegate) => {
  return http
    .post(`${API_URL.InsertDelegate}`, data, {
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

export const useActionInsertDelegate = () => {
  return useMutation<IResActionInsertDelegate, null, IReqActionInsertDelegate>({
    mutationFn: actionInsertDelegate,
  });
};
