import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetExportToExcelWithDateRange {
  Data: string;
}

export interface IReqGetExportToExcelWithDateRange {
  fromDate: string;
  toDate: string;
  employeeId: string;
  type: string;
}

export const getExportToExcelWithDateRange = (
  payLoad: IReqGetExportToExcelWithDateRange
) => {
  return http
    .get(`${API_URL.ExportToExcelWithDateRange}`, {
      params: {
        fromDate: payLoad.fromDate,
        toDate: payLoad.toDate,
        employeeId: payLoad.employeeId,
        type: payLoad.type,
      },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetExportToExcelWithDateRange = () => {
  return useMutation<
    IResGetExportToExcelWithDateRange,
    null,
    IReqGetExportToExcelWithDateRange
  >({
    mutationFn: getExportToExcelWithDateRange,
  });
};
