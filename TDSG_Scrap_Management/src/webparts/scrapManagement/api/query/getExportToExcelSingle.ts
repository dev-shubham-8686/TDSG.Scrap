import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetExportToExcelSingle {
  Data: string;
}

export const getExportToExcelSingle = (scrapId: string) => {
  return http
    .get(`${API_URL.ExportToExcelSingle}`, {
      params: { scrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetExportToExcelSingle = () => {
  return useMutation<IResGetExportToExcelSingle, null, string>({
    mutationFn: getExportToExcelSingle,
  });
};
