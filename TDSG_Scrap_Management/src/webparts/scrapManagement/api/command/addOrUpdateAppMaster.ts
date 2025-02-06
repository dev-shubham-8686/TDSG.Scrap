import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const useAddOrUpdateAppMaster = () => {
  return useMutation({
    mutationFn: async ({
      MasterName,
      data,
    }: {
      MasterName: string;
      data: any;
    }) => {
      const response = await http.post(
        `${API_URL.AppMaster_AddOrUpdate}?MasterName=${MasterName}`,
        data,
        {
          headers: {
            "Content-Type": "application/json",
          },
        }
      );
      return response.data;
    },
    onError: (error) => {
      console.error("Error occurred while saving data:", error);
    },
  });
};
