import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResDeleteScrapDetails {
  Data: boolean;
}

export const deleteScrapDetails = (ScrapDetailsId: string) => {
  return http
    .delete(`${API_URL.DeleteScrapDetails}`, {
      params: { ScrapDetailsId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error deleting data");
    });
};

export const useDeleteScrapDetails = () => {
  return useMutation<IResDeleteScrapDetails, null, string>({
    mutationFn: deleteScrapDetails,
  });
};
