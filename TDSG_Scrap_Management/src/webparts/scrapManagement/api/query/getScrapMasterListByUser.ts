import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";

// Function to fetch technical instruction list with pagination and filters
export const getScrapMasterListByUser = async (params: any) => {
  try {
    const response = await http.get(`${API_URL.GetScrapMasterListByUser}`, {
      params: {
        createdBy: params.createdBy, // dynamically use createdBy from params
        skip: (params.pagination.current - 1) * params.pagination.pageSize, // skip calculation
        take: params.pagination.pageSize || 10, // limit or take
        order: params.sorter.order || "Desc", // ASC or DESC
        orderBy: params.sorter.orderBy || "CreatedDate", // field to order by
        searchColumn: params.searchColumn || "", // if a specific column needs to be searched
        searchValue: params.searchText || "", // the search text
        DivisionID: params.DivisionID || "",
        DepartmentID: params.DepartmentID || "",
      },
    });

    return response.data; // Return the data from API
  } catch (error) {
    throw new Error("Error fetching data");
  }
};

export const useGetScrapMasterListByUser = () => {
  return useMutation({
    mutationFn: (params: any) => getScrapMasterListByUser(params),
  });
};
