import http from "../http";

export const deleteScrapDetails = (ScrapDetailsId: string): Promise<any> => {
    return http.delete(`/api/ScrapMaster/DeleteScrapDetails`, {
      params: { ScrapDetailsId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
  };