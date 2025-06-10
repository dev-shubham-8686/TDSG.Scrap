import { useQuery } from "@tanstack/react-query";

import http from "../http";
import { API_URL } from "../URLS";
//import { GET_MODELS } from "../../../URLs";

export interface IGetScrapMasterSelectionViewModel {
  CategoryMasterSelView: CategoryMasterSelView[];
  SubCategoryMasterSelView: SubCategoryMasterSelView[];
  MaterialTypeMasterSelView: MaterialTypeMasterSelView[];
  PlantCodeMasterSelView: PlantCodeMasterSelView[];
  ProductLineMasterSelView: ProductLineMasterSelView[];
  MovementTypeMasterSelView: MovementTypeMasterSelView[];
  SAPMasterSelView: SAPMasterSelView[];
  UOMMasterSelView: UOMMasterSelView[];
}

export interface CategoryMasterSelView {
  CategoryId: number;
  CategoryName?: string | null;
  IsDeleted?: boolean | null;
}

export interface SubCategoryMasterSelView {
  SubCategoryId: number;
  CategoryId?: number | null;
  SubCategoryName?: string | null;
  IsDeleted?: boolean | null;
}

export interface MaterialTypeMasterSelView {
  MaterialTypeId: number;
  MaterialTypeName?: string | null;
  IsDeleted?: boolean | null;
}

export interface MovementTypeMasterSelView {
  MovementTypeId: number;
  MovementTypeName?: string | null;
  IsDeleted?: boolean | null;
}

export interface PlantCodeMasterSelView {
  PlantCodeId: number;
  PlantCodeName?: string | null;
  PlantCode?: string | null;
  IsDeleted?: boolean | null;
}

export interface ProductLineMasterSelView {
  ProductLineId: number;
  ProductLineName?: string | null;
  ProductLineCode?: string | null;
  PlantCodeId?: number | null;
  IsDeleted?: boolean | null;
}

export interface MovementTypeMasterSelView {
  MovementTypeId: number;
  MovementTypeName?: string | null;
  IsDeleted?: boolean | null;
}

export interface SAPMasterSelView {
  SAPId: number;
  SAPName?: string | null;
  PlantCodeId?: number | null;
  IsDeleted?: boolean | null;
}

export interface UOMMasterSelView {
  UOMId: number;
  UOMName?: string | null;
  IsDeleted?: boolean | null;
}

const getScrapMasterSelection = async () => {
  const response = await http.get<{ Data: IGetScrapMasterSelectionViewModel }>(
    `${API_URL.GetScrapMasterSelection}`
  );
  return response.data.Data;
};

const useScrapMasterSelection = () =>
  useQuery<IGetScrapMasterSelectionViewModel>({
    queryKey: ["_getScrapMasterSelection"],
    queryFn: getScrapMasterSelection,
    refetchOnWindowFocus: false,
  });

export default useScrapMasterSelection;
