import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetScrapHistroyData{
    Data: GetScrapHistroyData[]
}

export interface GetScrapHistroyData {
  historyID: string;
    formID: string;
    formType: string;
    actionTakenDateTime?: string;
    status?: string;
    actionTakenBy?: string;
    actionTakenByUserID?: string;
    role?: string;
    comment?: string;
    actionType?: string;
    delegateUserId?: string;
    isActive: boolean;
}

export const getScrapHistroyData = (scrapId: string) => {
  return http
    .get(`${API_URL.GetScrapHistroyData}`, {
      params: { scrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetScrapHistroyData = () => {
  return useMutation<IResGetScrapHistroyData, null, string>({
    mutationFn: getScrapHistroyData,
  });
};
