import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IReqAddScrapMasterAttchment {
  //ScrapAttachmentId: string
  ScrapId?: string | null;
  DocumentName?: string | null;
  DocumentFilePath?: string | null;
}

export interface IResAddScrapMasterAttchment {
  Data: boolean;
}

export const addScrapMasterAttchment = ({
  UserId,
  data,
}: {
  UserId: string;
  data: IReqAddScrapMasterAttchment;
}) => {
  return http
    .post(`${API_URL.AddScrapMasterAttchment}?UserId=${UserId}`, data, {
      headers: {
        "Content-Type": "application/json",
      },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error occurred while saving data");
    });
};

export const useAddScrapMasterAttachment = () => {
  return useMutation<
    IResAddScrapMasterAttchment,
    null,
    { UserId: string; data: IReqAddScrapMasterAttchment }
  >({
    mutationFn: addScrapMasterAttchment,
  });
};
