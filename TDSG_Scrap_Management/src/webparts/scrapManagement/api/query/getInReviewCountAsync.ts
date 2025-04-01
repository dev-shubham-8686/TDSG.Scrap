import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetInReviewCountAsync {
  Data: number | null;
}

export const getInReviewCountAsync = () => {
  return http
    .get(`${API_URL.GetInReviewCountAsync}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const usegGetInReviewCountAsync = () => {
  return useMutation<IResGetInReviewCountAsync>({
    mutationFn: getInReviewCountAsync,
  });
};
