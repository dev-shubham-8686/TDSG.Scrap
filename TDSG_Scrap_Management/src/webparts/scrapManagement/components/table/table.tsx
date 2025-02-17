import * as React from "react";
import { useState, useEffect, useCallback } from "react";
import { Table as AntdTable, Button, Input, Select } from "antd";
import { SearchOutlined } from "@ant-design/icons";
import { ColumnsType, TablePaginationConfig } from "antd/es/table";
import { AnyObject } from "antd/es/_util/type";
import { DefaultOptionType } from "antd/es/cascader";

import useTable from "./useTable";
import { SorterResult } from "antd/es/table/interface";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faFileExport } from "@fortawesome/free-solid-svg-icons";
import ExportToExcel from "../common/ExportToExcel";
import { IGetDivision, useGetDivision } from "../../api/query/getDivision";
import {
  IGetDepartment,
  useGetDepartment,
} from "../../api/query/getDepartment";

interface ITable {
  className?: string;
  rowKey?: string;
  url?: string;
  columns: ColumnsType<AnyObject>;
  refetchKey?: number;
  rowClassName?: (row: any) => string;
  onRowSelectionChange?: (ids: number[]) => void;
  actions?: React.ReactNode;
  excelType: string;
}

interface IColumnFilter {
  columnName: string;
  columnFilterText: string;
}

const DEFAULT_PAGE_SIZE = 10;
export const pageSizeOptions: DefaultOptionType[] = [
  { label: "10 / page", value: 10 },
  { label: "20 / page", value: 20 },
  { label: "50 / page", value: 50 },
  { label: "100 / page", value: 100 },
];

const Table: React.FC<ITable> = ({
  className,
  columns,
  rowKey,
  url,
  refetchKey,
  rowClassName,
  onRowSelectionChange,
  actions,
  excelType,
}) => {
  const { isLoading, data, mutate } = useTable();
  const [currentPage, setCurrentPage] = useState(1);
  const [pageSize, setPageSize] = useState(DEFAULT_PAGE_SIZE);
  const [order, setOrder] = useState("");
  const [orderBy, setOrderBy] = useState("");
  const [columnFilter, setColumnFilter] = useState<IColumnFilter | null>(null);
  const [searchText, setSearchText] = useState("");
  const [divisionId, setDivisionId] = React.useState(null);
  const [departmentId, setDepartmentId] = React.useState(null);
  const [divisions, setDivisions] = React.useState<IGetDivision[]>([]);
  const [departments, setDepartments] = React.useState<IGetDepartment[]>([]);
  const exportRef = React.useRef<any>();

  const handleExportToExcel = (): void => {
    if (exportRef.current) {
      exportRef.current.openModal();
    }
  };

  const mutationOfUseGetDivision = useGetDivision();

  const fetchDivisions = async () => {
    try {
      const response = await mutationOfUseGetDivision.mutateAsync();
      setDivisions(response.Data);
    } catch (error) {
      console.error("Error fetching divisions", error);
    }
  };

  const mutationOfUseGetDepartment = useGetDepartment();

  const fetchDepartments = async () => {
    try {
      const response = await mutationOfUseGetDepartment.mutateAsync();
      setDepartments(response.Data);
    } catch (error) {
      console.error("Error fetching departments", error);
    }
  };

  React.useEffect(() => {
    void fetchDivisions();
    void fetchDepartments();
  }, []);

  const onChange = useCallback(
    (
      pagination: TablePaginationConfig,
      filters: Record<string, React.Key[] | null>,
      sorter: SorterResult<AnyObject>
    ) => {
      if (sorter.order && sorter.field) {
        setOrder(sorter.order.replace("end", ""));
        setOrderBy(sorter.field.toString());
      } else {
        setOrder("");
        setOrderBy("");
      }

      if (searchText) return;

      let columnName, columnFilterText;
      for (const [key, value] of Object.entries(filters)) {
        if (key && value?.[0]) {
          columnName = key;
          columnFilterText = value[0].toString();
        }
      }

      if (columnName && columnFilterText)
        setColumnFilter({ columnName, columnFilterText });
      else setColumnFilter(null);
    },
    [searchText]
  );

  const onPaginationChange = useCallback((page: number, pageSize: number) => {
    setCurrentPage(page);
    setPageSize(pageSize);
  }, []);

  const onSearchChange = useCallback(
    (
      e?:
        | React.MouseEvent<HTMLButtonElement, MouseEvent>
        | React.KeyboardEvent<HTMLInputElement>
    ) => {
      e?.preventDefault();

      setColumnFilter({ columnName: "", columnFilterText: searchText });
      setCurrentPage(1);
    },
    [searchText]
  );

  const onClear = useCallback(() => {
    setSearchText("");
    setColumnFilter({ columnName: "", columnFilterText: "" });
    setCurrentPage(1);
  }, []);

  useEffect(() => {
    if (url) {
      mutate({
        url: url,
        params: {
          skip: (currentPage - 1) * pageSize,
          take: pageSize,
          order: order || "Desc",
          orderBy: orderBy || "CreatedDate",
          searchColumn: columnFilter?.columnName ?? "",
          searchValue: columnFilter?.columnFilterText ?? "",
          departmentIdivisionID: divisionId ?? "",
          departmentID: departmentId ?? "",
        },
      });
    }
  }, [
    url,
    currentPage,
    pageSize,
    order,
    orderBy,
    columnFilter,
    refetchKey,
    divisionId,
    departmentId,
  ]);

  return (
    <>
      <div className="flex justify-between">
        <div className="w-96">
          <div className="flex gap-3 mb-3">
            <Input
              type="text"
              placeholder="Search Here"
              value={searchText}
              allowClear
              onChange={(e) => {
                setSearchText(e.target.value);
              }}
              onKeyDown={async (e) => {
                if (e.key === "Enter") {
                  onSearchChange(e);
                }
              }}
              onClear={onClear}
            />
            <div className="position-relative">
              {searchText && (
                <i
                  className="fa-solid fa-times position-absolute text-gray font-18"
                  style={{
                    left: "-2.25rem",
                    top: "50%",
                    transform: "translateY(-50%)",
                    cursor: "pointer",
                  }}
                  onClick={() => {
                    setSearchText("");
                    setColumnFilter(null);
                  }}
                />
              )}
              <Button
                type="primary"
                icon={<SearchOutlined />}
                onClick={() => onSearchChange()}
              >
                <i className="fa-solid fa-magnifying-glass me-1" /> Search
              </Button>
            </div>
          </div>
        </div>
        <div>{actions}</div>
        <div>
          <div>
            {/* Export to Excel button */}
            <Button type="primary" onClick={handleExportToExcel}>
              <FontAwesomeIcon
                title="View"
                icon={faFileExport}
                className="me-1"
              />
              Export to Excel
            </Button>
            <ExportToExcel ref={exportRef} type={excelType} />
          </div>
        </div>
      </div>
      <div className="flex gap-3 mb-3">
        <Select
          placeholder="Select Division"
          value={divisionId}
          onChange={(value) => setDivisionId(value)}
          style={{ width: "200px" }}
          allowClear
          options={divisions.map((div) => ({
            value: div.DivisionID,
            label: div.Name,
          }))}
        />

        <Select
          placeholder="Select Department"
          value={departmentId}
          onChange={(value) => setDepartmentId(value)}
          style={{ width: "200px" }}
          allowClear
          options={departments.map((dept) => ({
            value: dept.DepartmentID,
            label: dept.Name,
          }))}
        />
      </div>
      <AntdTable
        className={className}
        columns={columns}
        dataSource={data?.data}
        scroll={{ x: 500, y: 300 }}
        loading={isLoading}
        onChange={onChange}
        rowClassName={rowClassName}
        rowKey={rowKey}
        rowSelection={
          onRowSelectionChange
            ? { type: "checkbox", onChange: onRowSelectionChange }
            : undefined
        }
        pagination={{
          current: currentPage,
          pageSize: pageSize,
          total: data?.totalCount,
          showSizeChanger: false,
          onChange: onPaginationChange,
          showTotal: (total, range) => (
            <div className="d-flex align-items-center gap-3">
              <span style={{ marginRight: "auto" }}>
                Showing {range[0]}-{range[1]} of {total} items
              </span>
              <Select
                defaultValue={pageSize}
                value={pageSize}
                onChange={(value) => setPageSize(value)}
                options={pageSizeOptions}
              />
            </div>
          ),
        }}
      />
    </>
  );
};

export default Table;
