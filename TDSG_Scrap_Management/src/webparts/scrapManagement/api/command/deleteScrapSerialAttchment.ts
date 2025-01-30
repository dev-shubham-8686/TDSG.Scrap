import http from "../http";

export const deleteScrapSerialAttchment = (ScrapDetailsAttachmentId: string): Promise<any> => {
    return http.delete(`/api/ScrapMaster/DeleteScrapSerialAttchment`, {
      params: { ScrapDetailsAttachmentId },
    })
    .then((response) => {
      return response.data; // Return the response data
    })
    .catch((error) => {
      throw new Error("Error deleting data"); // Handle errors
    });
  };