import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResDeleteReUseScrapDetails {
  Data: boolean;
}

export const deleteReUseScrapDetails = (ReUseScrapDetailsId: string) => {
  return http
    .delete(`${API_URL.DeleteReUseScrapDetails}`, {
      params: { ReUseScrapDetailsId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error deleting data");
    });
};

export const useDeleteReUseScrapDetails = () => {
  return useMutation<IResDeleteReUseScrapDetails, null, string>({
    mutationFn: deleteReUseScrapDetails,
  });
};
