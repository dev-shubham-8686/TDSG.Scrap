import http from "../http";

export const deleteScrapMasterAttchment = (ScrapAttachmentId: string): Promise<any> => {
    return http.delete(`/api/ScrapMaster/DeleteScrapMasterAttchment`, {
      params: { ScrapAttachmentId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
  };