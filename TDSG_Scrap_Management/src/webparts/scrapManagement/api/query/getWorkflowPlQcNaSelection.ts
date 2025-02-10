import { useMutation } from "@tanstack/react-query";
import http from "../http";
import { API_URL } from "../URLS";


export interface IResGetWorkflowPlQcNaSelection{
  Id: number,
  Type: string
}

export const getWorkflowPlQcNaSelection = () => {
  return http
    .get(`${API_URL.WorkflowPlQcNaSelection}`)
    .then((response) => {
      return response.data;
    })
    .catch((error) => {
      throw new Error("Error fetching data");
    });
};

export const useGetWorkflowPlQcNaSelection = () => {
  return useMutation<IResGetWorkflowPlQcNaSelection>({
    mutationFn: getWorkflowPlQcNaSelection,
  });
};
