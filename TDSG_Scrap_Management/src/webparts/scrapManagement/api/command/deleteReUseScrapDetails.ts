import http from "../http";

export const deleteReUseScrapDetails = (ReUseScrapDetailsId: string): Promise<any> => {
    return http.delete(`/api/ScrapMaster/DeleteReUseScrapDetails`, {
      params: { ReUseScrapDetailsId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
  };