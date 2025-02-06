import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

// Function to get technical instruction by ID
export const getDepartment = (): Promise<any> => {
  return http
    .get(`${API_URL.GetDepartment}`)
    .then((response) => {
      return response.data; // Return the data from the response
    })
    .catch((error) => {
      throw new Error("Error fetching data"); // Handle errors
    });
};

export const useGetDepartment = () => {
  return useMutation({
    mutationFn: getDepartment,
  });
};
