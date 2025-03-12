import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqActionIgSaveOrSubmit {
  WorkflowId: string;
  ScrapId: string;
  DocNumOne?: string | null;
  DocNumTwo?: string | null;
  MovementTypeId?: string | null;
  MovementTypeMaster_Other?: string | null; 
  Action: string;
}

export interface IResActionIgSaveOrSubmit {
  Data: boolean;
}

export const actionIgSaveOrSubmit = (data: IReqActionIgSaveOrSubmit) => {
  return http
    .post(`${API_URL.IgSaveOrSubmitAction}`, data, {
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

export const useActionIgSaveOrSubmit = () => {
  return useMutation<IResActionIgSaveOrSubmit, null, IReqActionIgSaveOrSubmit>({
    mutationFn: actionIgSaveOrSubmit,
  });
};
