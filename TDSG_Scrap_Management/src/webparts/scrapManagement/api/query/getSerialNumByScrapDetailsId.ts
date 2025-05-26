import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetSerialNumByScrapDetailsId {
  Data: IGetSerialNumByScrapDetailsId[];
}

export interface IGetSerialNumByScrapDetailsId {
  SerialNumId: string;
  ScrapDetailsId?: string | null;
  SerialNumText?: string | null;
}

export const getSerialNumByScrapDetailsId = (ScrapDetailsId: string) => {
  return http
    .get(`${API_URL.GetSerialNumByScrapDetailsId}`, {
      params: { ScrapDetailsId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetSerialNumByScrapDetailsId = () => {
  return useMutation<IResGetSerialNumByScrapDetailsId, null, string>({
    mutationFn: getSerialNumByScrapDetailsId,
  });
};
