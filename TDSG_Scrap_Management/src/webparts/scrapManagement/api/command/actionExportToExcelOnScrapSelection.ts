import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqActionExportToExcelOnScrapSelection {
  ScrapIds: number[];
}

export interface IResActionExportToExcelOnScrapSelection {
  Data: string;
}

export const actionExportToExcelOnScrapSelection = (data: IReqActionExportToExcelOnScrapSelection) => {
  return http
    .post(`${API_URL.ExportToExcelOnScrapSelection}`, data, {
      headers: {
        "Content-Type": "application/json",
      },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error occurred while saving data");
    });
};

export const useActionExportToExcelOnScrapSelection = () => {
  return useMutation<IResActionExportToExcelOnScrapSelection, null, IReqActionExportToExcelOnScrapSelection>({
    mutationFn: actionExportToExcelOnScrapSelection,
  });
};
