import http from "../http";

export const scrapMasterDelete = (ScrapId: string): Promise<any> => {
    return http.delete(`/api/ScrapMaster/ScrapMasterDelete`, {
      params: { ScrapId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
  };