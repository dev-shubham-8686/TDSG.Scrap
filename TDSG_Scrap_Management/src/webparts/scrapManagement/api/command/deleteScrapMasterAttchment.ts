import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResDeleteScrapMasterAttchment{
  Data: boolean
}

export const deleteScrapMasterAttchment = (
  ScrapAttachmentId: string
): Promise<any> => {
  return http
    .delete(`${API_URL.DeleteScrapMasterAttchment}`, {
      params: { ScrapAttachmentId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
};

export const useDeleteScrapMasterAttchment = () => {
  return useMutation<IResDeleteScrapMasterAttchment, null, string>({
    mutationFn: deleteScrapMasterAttchment,
  });
};
