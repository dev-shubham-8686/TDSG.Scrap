import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResScrapMasterDelete {
  Data: boolean;
}

export const scrapMasterDelete = (ScrapId: string) => {
  return http
    .delete(`${API_URL.ScrapMasterDelete}`, {
      params: { ScrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error deleting data");
    });
};

export const useScrapMasterDelete = () => {
  return useMutation<IResScrapMasterDelete, null, string>({
    mutationFn: scrapMasterDelete,
  });
};
