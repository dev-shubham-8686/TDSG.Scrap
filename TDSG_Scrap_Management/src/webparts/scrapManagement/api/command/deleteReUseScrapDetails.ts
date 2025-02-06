import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const deleteReUseScrapDetails = (
  ReUseScrapDetailsId: string
): Promise<any> => {
  return http
    .delete(`${API_URL.DeleteReUseScrapDetails}`, {
      params: { ReUseScrapDetailsId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
};

export const useDeleteReUseScrapDetails = () => {
  return useMutation({
    mutationFn: deleteReUseScrapDetails,
  });
};
