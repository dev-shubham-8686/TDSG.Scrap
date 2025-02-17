import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IResGetQcMembersData{
    Data: IResGetQcMembersModel
}

export interface IResGetQcMembersModel{
    PlantCodes: IPlantSelection[]
    QcMemberMasterViews: IQcMemberMasterView[]
}

export interface IPlantSelection {
    PlantCodeId: number;
    PlantCode?: string | null;

}

export interface IQcMemberMasterView {
    Id: number;
    PlantCodeId?: number | null;
    UserId?: number | null;
    IsActive?: boolean | null;
    PlantCode?: string | null;
    EmployeeName?: string | null;
    Email?: string | null;
}

export const getQcMembers = () => {
  return http
    .get(`${API_URL.GetQcMembers}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetQcMembers = () => {
  return useMutation<IResGetQcMembersData>({
    mutationFn: getQcMembers,
  });
};
