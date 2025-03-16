import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqUpdateApproveAskToAmend {
  workflowId: string;
  type: string;
  comment: string;
  scrapId: string;
  isSapReversal?: string | null;
}

export interface IResUpdateApproveAskToAmend {
  Data: boolean;
}

export const updateApproveAskToAmend = (data: IReqUpdateApproveAskToAmend) => {
  return http
    .post(`${API_URL.UpdateApproveAskToAmend}`, null, { params: { ...data } })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error occurred while saving data");
    });
};

export const useUpdateApproveAskToAmend = () => {
  return useMutation<
    IResUpdateApproveAskToAmend,
    null,
    IReqUpdateApproveAskToAmend
  >({
    mutationFn: updateApproveAskToAmend,
  });
};
