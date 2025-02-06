import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

const addOrUpdateAppMaster = async ({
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
};

export const useAddOrUpdateAppMaster = () => {
  return useMutation({
    mutationFn: addOrUpdateAppMaster,
  });
};
