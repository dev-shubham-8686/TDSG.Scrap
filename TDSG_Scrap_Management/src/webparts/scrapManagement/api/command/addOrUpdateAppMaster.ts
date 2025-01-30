import http from "../http";

export const addOrUpdateAppMaster = (MasterName: string, data: any): Promise<any> => {
    return http
      .post(`/api/AppMaster/AddOrUpdate?MasterName=${MasterName}`, data, {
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