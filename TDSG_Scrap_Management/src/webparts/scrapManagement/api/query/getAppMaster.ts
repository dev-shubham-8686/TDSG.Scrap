import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const getAppMaster = (MasterName: string) => {
  return http
    .get(`${API_URL.AppMaster_Get}`, {
      params: { MasterName },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetAppMaster = () => {
  return useMutation({
    mutationFn: (MasterName: string) => getAppMaster(MasterName),
  });
};
