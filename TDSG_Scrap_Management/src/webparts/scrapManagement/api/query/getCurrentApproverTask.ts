import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IGetCurrentApproverTask {
  workflowId: number;
  userId?: string | null;
  status?: string | null;
  seqNumber?: number | null;
  isSubstitute?: boolean | null;
  isNA?: boolean | null;
}

export interface IResGetCurrentApproverTask {
  Data: any;
}

export const getCurrentApproverTask = (scrapId: string) => {
  return http
    .get(`${API_URL.GetCurrentApproverTask}`, {
      params: { scrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetCurrentApproverTask = () => {
  return useMutation<IResGetCurrentApproverTask, null, string>({
    mutationFn: getCurrentApproverTask,
  });
};
