import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

// Function to get technical instruction by ID
export const getDivision = (): Promise<any> => {
  return http
    .get(`${API_URL.GetDivision}`)
    .then((response) => {
      return response.data; // Return the data from the response
    })
    .catch((error) => {
      throw new Error("Error fetching data"); // Handle errors
    });
};

export const useGetDivision = () => {
  return useMutation({
    mutationFn: getDivision,
  });
};
