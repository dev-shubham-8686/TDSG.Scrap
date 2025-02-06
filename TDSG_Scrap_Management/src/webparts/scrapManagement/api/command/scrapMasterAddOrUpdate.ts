import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface ScrapMasterAddOrUpdateDto {
  ScrapId: number;
  ScrapTicketNo?: string | null;
  RequestBy?: string | null;
  DivisionId?: number | null;
  DepartmentId?: number | null;
  MovementTypeId?: number | null;
  CategoryId?: number | null;
  SubCategoryId?: number | null;
  PlantCodeId?: number | null;
  PlantNameId?: number | null;
  ProductionLineId?: number | null;
  MaterialTypeId?: number | null;
  GlCode?: string | null;
  CostCenter?: string | null;
  Comments?: string | null;
  IsReUseMaterial?: boolean | null;
  IsReadAttachedDoc?: boolean | null;
  Status?: string | null;
  IsSubmit?: boolean | null;
  UserId?: number | null;
  ScrapMasterAttachmentAdds: ScrapMasterAttachmentAdd[];
  ScrapMasterDetailsAdds: ScrapMasterDetailsAdd[];
  ReUseScrapMasterDetailsAdds: ReUseScrapMasterDetailsAdd[];
}

export interface ScrapMasterAttachmentAdd {
  ScrapAttachmentId: number;
  ScrapId?: number | null;
  DocumentName?: string | null;
  DocumentFilePath?: string | null;
}

export interface ScrapMasterDetailsAttachmentAdd {
  ScrapDetailsAttachmentId: number;
  ScrapDetailsId?: number | null;
  DocumentName?: string | null;
  DocumentFilePath?: string | null;
}

export interface ScrapMasterDetailsAdd {
  ScrapDetailsId: number;
  ScrapId?: number | null;
  Description?: string | null;
  MaterialCode?: string | null;
  Quantity?: string | null;
  UOMId?: number | null;
  SAPAreaId?: number | null;
  GlCode?: string | null;
  Memo?: string | null;
  //SerialNumMasterAdds: SerialNumMasterAdd[]| [];
  //ScrapMasterDetailsAttachmentAdd: ScrapMasterDetailsAttachmentAdd[]| [];
}

export interface ReUseScrapMasterDetailsAdd {
  ReUseScrapDetailsId: number;
  ScrapId?: number | null;
  Description?: string | null;
  MaterialCode?: string | null;
  Quantity?: string | null;
  UOMId?: number | null;
  SAPAreaId?: number | null;
  GlCode?: string | null;
  Memo?: string | null;
}

export interface SerialNumMasterAdd {
  SerialNumId: number;
  ScrapDetailsId: number | null;
  SerialNumText: string | null;
}

// Function to create or update technical instruction
export const scrapMasterAddOrUpdate = (
  data: ScrapMasterAddOrUpdateDto
): Promise<any> => {
  return http
    .post(`${API_URL.ScrapMasterAddOrUpdate}`, data, {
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

export const useScrapMasterAddOrUpdate = () => {
  return useMutation({
    mutationFn: scrapMasterAddOrUpdate,
  });
};
