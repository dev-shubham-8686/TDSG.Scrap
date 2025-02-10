import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetScrapWorkFlow{
    WorkflowId: string;
    FormName?: string;
    FormId?: string;
    AssignedToUserId?: string;
    DelegateUserId?: string;
    DelegateBy?: string;
    DelegateOn?: string;
    Status?: string;
    Role?: string;
    DisplayName?: string;
    SequenceNo?: string;
    Comments?: string;
    ActionTakenBy?: string;
    ActionTakenDate?: string;
    CreatedBy?: string;
    CreatedAt: string;
    UpdatedBy?: string;
    UpdatedAt?: string;
    IsActive?: boolean;
    employeeName?: string;
    employeeNameWithoutCode?: string;
    email?: string;
}

export const getScrapWorkFlow = (scrapId: string) => {
  return http
    .get(`${API_URL.GetScrapWorkFlow}`, {
      params: { scrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetScrapWorkFlow = () => {
  return useMutation<any, null, string>({
    mutationFn: getScrapWorkFlow,
  });
};
