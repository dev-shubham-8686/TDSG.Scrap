import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResDownloadSerialNumbers {
  Data: string;
}

export const getDownloadSerialNumbers = (
  ScrapDetailsId: string
): Promise<IResDownloadSerialNumbers> => {
  return http
    .get<IResDownloadSerialNumbers>(`${API_URL.DownloadSerialNumbers}`, {
      params: { ScrapDetailsId },
    })
    .then((response) => response.data)
    .catch(() => {
      throw new Error("Error fetching serial number data");
    });
};

export const useDownloadSerialNumbers = () => {
  return useMutation<IResDownloadSerialNumbers, Error, string>({
    mutationFn: (ScrapDetailsId: string) =>
      getDownloadSerialNumbers(ScrapDetailsId),
  });
};
