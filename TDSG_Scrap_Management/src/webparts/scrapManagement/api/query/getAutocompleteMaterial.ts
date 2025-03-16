import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export interface IGetAutocompleteMaterial {
  materialDescription?: string | null;
  materialCode?: string | null;
  plantCodeId?: string | null;
}

export interface IResGetAutocompleteMaterial {
  Data: IGetAutocompleteMaterialDto[];
}

export interface IGetAutocompleteMaterialDto{
  MaterialId: number;
  MaterialCode?: string;
  MaterialDescription?: string;
  IsDeleted?: boolean
}

export const getAutocompleteMaterial = (data: IGetAutocompleteMaterial) => {
  return http
    .get(`${API_URL.AutocompleteMaterial}`, {
      params: { materialCode: data.materialCode, materialDescription: data.materialDescription, plantCodeId: data.plantCodeId },
    })
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetAutocompleteMaterial = () => {
  return useMutation<IResGetAutocompleteMaterial, null, IGetAutocompleteMaterial>({
    mutationFn: getAutocompleteMaterial,
  });
};
