import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const scrapMasterDelete = (ScrapId: string): Promise<any> => {
  return http
    .delete(`${API_URL.ScrapMasterDelete}`, {
      params: { ScrapId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
};

export const useScrapMasterDelete = () => {
  return useMutation({
    mutationFn: scrapMasterDelete,
  });
};
