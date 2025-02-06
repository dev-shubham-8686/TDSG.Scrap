import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const getScrapMasterById = (ScrapId: string) => {
  return http
    .get(`${API_URL.GetScrapMasterById}`, {
      params: { ScrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetScrapMasterById = () => {
  return useMutation({
    mutationFn: (ScrapId: string) => getScrapMasterById(ScrapId),
  });
};
