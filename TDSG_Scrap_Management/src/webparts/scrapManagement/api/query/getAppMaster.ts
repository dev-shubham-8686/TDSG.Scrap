import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

// Function to get technical instruction by ID
export const getAppMaster = (MasterName: string): Promise<any> => {
  return http
    .get(`${API_URL.AppMaster_Get}`, {
      params: { MasterName },
    })
    .then((response) => {
      return response.data; // Return the data from the response
    })
    .catch((error) => {
      throw new Error("Error fetching data"); // Handle errors
    });
};

export const useGetAppMaster = () => {
  return useMutation({
    mutationFn: (MasterName: string) => getAppMaster(MasterName),
  });
};
