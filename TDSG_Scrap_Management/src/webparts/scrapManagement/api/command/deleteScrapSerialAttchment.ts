import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const deleteScrapSerialAttchment = (
  ScrapDetailsAttachmentId: string
): Promise<any> => {
  return http
    .delete(`${API_URL.DeleteScrapSerialAttchment}`, {
      params: { ScrapDetailsAttachmentId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
};

export const useDeleteScrapSerialAttchment = () => {
  return useMutation({
    mutationFn: deleteScrapSerialAttchment,
  });
};
