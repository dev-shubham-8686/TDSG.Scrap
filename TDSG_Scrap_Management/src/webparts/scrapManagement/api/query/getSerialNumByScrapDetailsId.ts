import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const getSerialNumByScrapDetailsId = (ScrapDetailsId: string) => {
  return http
    .get(`${API_URL.GetSerialNumByScrapDetailsId}`, {
      params: { ScrapDetailsId },
    })
    .then((response) => {
      return response.data; // Return the data from the response
    })
    .catch((error) => {
      throw new Error("Error fetching data"); // Handle errors
    });
};

export const useGetSerialNumByScrapDetailsId = () => {
  return useMutation({
    mutationFn: (ScrapDetailsId: string) =>
      getSerialNumByScrapDetailsId(ScrapDetailsId),
  });
};
