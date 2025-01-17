import http from "../http";


export interface ScrapMasterAddOrUpdateDto {
    ScrapId: number;
    ScrapTicketNo?: string;
    RequestBy?: string;
    DivisionId?: number;
    DepartmentId?: number;
    MovementTypeId?: number;
    CategoryId?: number;
    SubCategoryId?: number;
    PlantCodeId?: number;
    PlantNameId?: number;
    ProductionLineId?: number;
    MaterialTypeId?: number;
    GlCode?: string;
    CostCenter?: string;
    Comments?: string;
    IsReUseMaterial?: boolean;
    IsReadAttachedDoc?: boolean;
    Status?: string;
    IsSubmit?: boolean;
    UserId?: number;
    ScrapMasterAttachmentAdds: ScrapMasterAttachmentAdd[];
    ScrapMasterDetailsAdds: ScrapMasterDetailsAdd[];
    ReUseScrapMasterDetailsAdds: ReUseScrapMasterDetailsAdd[];
  }
  
  export interface ScrapMasterAttachmentAdd {
    ScrapAttachmentId: number;
    ScrapId?: number;
    DocumentName?: string;
    DocumentFilePath?: string;
  }
  
  export interface ScrapMasterDetailsAdd {
    ScrapDetailsId: number;
    ScrapId?: number;
    Description?: string;
    MaterialCode?: string;
    Quantity?: string;
    UOMId?: number;
    SAPAreaId?: number;
    GlCode?: string;
    Memo?: string;
  }
  
  export interface ReUseScrapMasterDetailsAdd {
    ReUseScrapDetailsId: number;
    ScrapId?: number;
    Description?: string;
    MaterialCode?: string;
    Quantity?: string;
    UOMId?: number;
    SAPAreaId?: number;
    GlCode?: string;
    Memo?: string;
  }
  

// Function to create or update technical instruction
export const scrapMasterAddOrUpdate = (data: ScrapMasterAddOrUpdateDto): Promise<any> => {
    return http
      .post(`/api/ScrapMaster/ScrapMasterAddOrUpdate`, data, {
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