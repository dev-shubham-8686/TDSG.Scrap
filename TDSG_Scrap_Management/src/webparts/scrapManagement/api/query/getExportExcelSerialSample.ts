import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetExportExcelSerialSample {
  Data: string;
}

export const getExportExcelSerialSample = () => {
  return http
    .get(`${API_URL.ExportExcelSerialSample}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useExportExcelSerialSample = () => {
  return useMutation<IResGetExportExcelSerialSample>({
    mutationFn: getExportExcelSerialSample,
  });
};
