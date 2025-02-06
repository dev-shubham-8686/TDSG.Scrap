import { useMutation } from "@tanstack/react-query";

import http from "../../api/http";
import { ObjectType } from "../../interface";

interface IGridParams {
  createdBy?: number;
  url?: string;
  params?: ObjectType;
}

interface IResponse {
  data: any[];
  totalCount: number;
}


const getGridData = async (param: IGridParams) => {
  if (!param.url) return;

  const response = await http.get<any>(param.url, {
    params: { ...param.params },
  });
  console.log(response);
  if (response?.data?.length > 0) {
    return { data: response.data, totalCount: response?.data[0].totalCount };
  } else {
    return { data: [], totalCount: 0 };
  }
};

const useGrid = () =>
  useMutation<IResponse | undefined, null, IGridParams>({
    mutationKey: ["grid"],
    mutationFn: getGridData,
    networkMode: "always",
    cacheTime: 0,
  });

export default useGrid;
