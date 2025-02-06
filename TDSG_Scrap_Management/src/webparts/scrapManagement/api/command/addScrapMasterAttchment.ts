import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const addScrapMasterAttchment = ({
  UserId,
  data,
}: {
  UserId: string;
  data: any;
}) => {
  return http
    .post(`${API_URL.AddScrapMasterAttchment}?UserId=${UserId}`, data, {
      headers: {
        "Content-Type": "application/json",
      },
    })
    .then((response) => {
      return response.data; // Return the data from the response
    })
    .catch((error) => {
      // Something happened in setting up the request that triggered an Error
      throw new Error("Error occurred while saving data");
    });
};

export const useAddScrapMasterAttachment = () => {
  return useMutation({
    mutationFn: addScrapMasterAttchment,
  });
};
