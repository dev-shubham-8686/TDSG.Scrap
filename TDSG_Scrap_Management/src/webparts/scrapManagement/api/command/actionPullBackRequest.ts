import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqPullBack {
    scrapId: string
    comments: string
}

export interface IResPullBack{
    Data: boolean
  }


export const pullBack = (data: IReqPullBack) => {
  return http
    .post(`${API_URL.PullBackRequest}`, null, { params: { ...data } })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error occurred while saving data");
    });
};

export const usePullBack = () => {
  return useMutation<IResPullBack, null, IReqPullBack>({
    mutationFn: pullBack,
  });
};
