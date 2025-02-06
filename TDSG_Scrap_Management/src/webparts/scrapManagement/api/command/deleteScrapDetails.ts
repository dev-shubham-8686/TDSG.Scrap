import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const deleteScrapDetails = (ScrapDetailsId: string): Promise<any> => {
  return http
    .delete(`${API_URL.DeleteScrapDetails}`, {
      params: { ScrapDetailsId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
};

export const useDeleteScrapDetails = () => {
  return useMutation({
    mutationFn: deleteScrapDetails,
  });
};
