import http from "../http";

// Function to get technical instruction by ID
export const getDivision = (): Promise<any> => {
    return http.get(`/api/ScrapMaster/getDivision`)
    .then((response) => {
      return response.data; // Return the data from the response
    })
    .catch((error) => {
      throw new Error("Error fetching data"); // Handle errors
    });
  };