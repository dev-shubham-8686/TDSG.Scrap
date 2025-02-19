import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetExportToExcelSingle {
  Data: string;
}

export const getExportToPdf = (scrapId: string) => {
  return http
    .get(`${API_URL.ExportToPdf}`, {
      params: { scrapId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetExportToPdf = () => {
  return useMutation<IResGetExportToExcelSingle, null, string>({
    mutationFn: getExportToPdf,
  });
};
