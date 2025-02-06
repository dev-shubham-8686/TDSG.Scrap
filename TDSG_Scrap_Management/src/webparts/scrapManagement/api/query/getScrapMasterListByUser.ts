import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

export const getScrapMasterListByUser = async (params: any) => {
  try {
    const response = await http.get(`${API_URL.GetScrapMasterListByUser}`, {
      params: {
        createdBy: params.createdBy,
        skip: (params.pagination.current - 1) * params.pagination.pageSize,
        take: params.pagination.pageSize || 10,
        order: params.sorter.order || "Desc", // ASC or DESC
        orderBy: params.sorter.orderBy || "CreatedDate",
        searchColumn: params.searchColumn || "",
        searchValue: params.searchText || "",
        DivisionID: params.DivisionID || "",
        DepartmentID: params.DepartmentID || "",
      },
    });

    return response.data;
  } catch (error) {
    throw new Error("Error fetching data");
  }
};

export const useGetScrapMasterListByUser = () => {
  return useMutation({
    mutationFn: (params: any) => getScrapMasterListByUser(params),
  });
};
