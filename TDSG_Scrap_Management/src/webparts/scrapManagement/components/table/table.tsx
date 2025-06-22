import * as React from "react";
import { useState, useEffect, useCallback } from "react";
import {
  Table as AntdTable,
  Button,
  Input,
  Modal,
  Select,
  Spin,
  Switch,
} from "antd";
import { SearchOutlined } from "@ant-design/icons";
import { ColumnsType, TablePaginationConfig } from "antd/es/table";
import { AnyObject } from "antd/es/_util/type";
import { DefaultOptionType } from "antd/es/cascader";

import useTable from "./useTable";
import { SorterResult } from "antd/es/table/interface";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faFileExport } from "@fortawesome/free-solid-svg-icons";

import { IGetDivision, useGetDivision } from "../../api/query/getDivision";
import {
  IGetDepartment,
  useGetDepartment,
} from "../../api/query/getDepartment";
import { REQUEST_STATUS } from "../../GLOBAL_CONSTANT";
import displayjsx from "../../utils/displayjsx";
import { useActionGenerateRingi } from "../../api/command/actionGenerateRingi";
import ExportToExcel from "../common/ExportToExcel";
import { useActionExportToExcelOnScrapSelection } from "../../api/command/actionExportToExcelOnScrapSelection";
import { downloadExcelFile } from "../../api/utility/utility";
import { HelperMessages } from "../../utils/helper";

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
  onCallBack?: (call: boolean) => Promise<void>;
  switchTab?: (key: string) => void;
  showRingi?: boolean;
  isFromIGTeam?: boolean;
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
  onCallBack,
  switchTab,
  showRingi,
  isFromIGTeam,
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
  const [selectedPlantId, setSelectedPlantId] = useState<number | null>(null);
  const [selectedRowKeys, setSelectedRowKeys] = useState<number[]>([]);

  const [visible, setVisible] = React.useState(false);
  const [comment, setComment] = React.useState("");
  const [ringiLoading, setRingiLoading] = React.useState(false);
  const [excelLoading, setExcelLoading] = React.useState(false);
  const [tableKey, setTableKey] = useState(0);
  const [isRingiSelection, setIsRingiSelection] = useState(false);
  const [selectedRowsForExcel, setSelectedRowsForExcel] = useState<any[]>([]);
  const [ringiRefetchKey, setRingiRefetchKey] = useState<number>(0);

  const handleExportToExcel = (): void => {
    if (exportRef.current) {
      exportRef.current.openModal();
    }
  };

  const mutationOfUseGetDivision = useGetDivision();
  const mutationOfUseActionGenerateRingi = useActionGenerateRingi();
  const mutationOfUseActionExportToExcelOnScrapSelection =
    useActionExportToExcelOnScrapSelection();

  const fetchDivisions = async () => {
    try {
      const response = await mutationOfUseGetDivision.mutateAsync();
      setDivisions(response.Data);
    } catch (error) {}
  };

  const mutationOfUseGetDepartment = useGetDepartment();

  const fetchDepartments = async () => {
    try {
      const response = await mutationOfUseGetDepartment.mutateAsync();
      setDepartments(response.Data);
    } catch (error) {}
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
          divisionID: divisionId ?? "",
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
    ringiRefetchKey,
  ]);

  // Handle checkbox selection
  const onSelectionChange = (
    selectedKeys: React.Key[],
    selectedRows: any[]
  ) => {
    if (selectedRows.length === 0) {
      // If no rows selected, reset state
      setSelectedPlantId(null);
      setSelectedRowKeys([]);
      return;
    }

    // Get the plantId of the first selected row
    const firstPlantId = selectedRows[0].PlantId;

    // Check if all selected rows have the same PlantId
    const allSamePlant = selectedRows.every(
      (row) => row.PlantId === firstPlantId
    );

    if (allSamePlant) {
      setSelectedPlantId(firstPlantId); // Update selected plant ID
      setSelectedRowKeys(selectedKeys as number[]);

      if (onRowSelectionChange) {
        onRowSelectionChange(selectedKeys as number[]);
      }
    } else {
      // Show validation error
      void displayjsx.showErrorMsg(
        "You can only select records with the same Plant Code."
      );
    }
  };

  const showModal = () => setVisible(true);
  // Get selected rows
  const handleGetSelectedRows = () => {
    if (selectedRowKeys.length === 0) {
      void displayjsx.showErrorMsg("Please select the scrap ticket.");
      return;
    }
    setComment("");
    showModal();
  };

  const handleFinalSubmit = async () => {
    if (comment.length > 1000) {
      void displayjsx.showErrorMsg(
        "Comment length cannot exceed 1000 characters."
      );
      return;
    }
    setRingiLoading(true);
    try {
      await mutationOfUseActionGenerateRingi.mutateAsync({
        ScrapIds: selectedRowKeys,
        Purpose: comment,
      });
      void displayjsx.showSuccess(HelperMessages.RingiAddMsg);
    } catch (error) {
      setRingiLoading(false);
    } finally {
      setRingiLoading(false);
      setVisible(false);
      setIsRingiSelection(true);
      setSelectedRowsForExcel([]);
      setSelectedPlantId(null);
      setSelectedRowKeys([]);
      setRingiRefetchKey((c) => c + 1);
      setTableKey((prev) => prev + 1);
    }
  };

  const handleToggleChange = (checked: boolean) => {
    setIsRingiSelection(checked);
    setSelectedRowsForExcel([]);
    setSelectedRowKeys([]);
    setTableKey((prev) => prev + 1);
  };

  const onExcelSelectionChange = (
    selectedRowKeys: React.Key[],
    selectedRows: any[]
  ) => {
    setSelectedRowsForExcel(selectedRowKeys as number[]);
  };

  const handleSelectionOfExportToExcel = async () => {
    if (selectedRowsForExcel.length === 0) {
      void displayjsx.showErrorMsg("No rows selected for scrap ticket.");
      return;
    }

    try {
      setExcelLoading(true);
      const data =
        await mutationOfUseActionExportToExcelOnScrapSelection.mutateAsync({
          ScrapIds: selectedRowsForExcel,
        });
      downloadExcelFile(data.Data, "ScrapTickets");
      void displayjsx.showSuccess(HelperMessages.ExcelExportMsg);
      setTableKey((prev) => prev + 1);
      setExcelLoading(false);
    } finally {
      setSelectedRowsForExcel([]);
      setExcelLoading(false);
    }
  };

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

            <Select
              placeholder="Select Division"
              value={divisionId}
              onChange={(value) => setDivisionId(value)}
              allowClear
              popupMatchSelectWidth={false}
              showSearch
              optionFilterProp="label"
              options={divisions.map((div) => ({
                value: div.DivisionID,
                label: div.Name,
              }))}
            />

            <Select
              placeholder="Select Department"
              value={departmentId}
              popupMatchSelectWidth={false}
              onChange={(value) => setDepartmentId(value)}
              allowClear
              showSearch
              optionFilterProp="label"
              options={departments
                .filter((dept) => !divisionId || dept.DivisionID == divisionId)
                .map((dept) => ({
                  value: dept.DepartmentID,
                  label: dept.Name,
                }))}
            />
          </div>
        </div>
        <div>{actions}</div>

        <div className="flex gap-3">
          {showRingi && isFromIGTeam && (
            <>
              <span>Enable Ringi Selection</span>
              <Switch
                checked={isRingiSelection}
                onChange={handleToggleChange}
              />
            </>
          )}

          {onRowSelectionChange &&
            (isRingiSelection ? (
              <div>
                <Button type="primary" onClick={handleGetSelectedRows}>
                  Generate Ringi
                </Button>
              </div>
            ) : (
              <div>
                <Button type="primary" onClick={handleSelectionOfExportToExcel}>
                  Export Selected Scrap Data to Excel
                  {/* Generate Excel File for Scrap Selection */}
                </Button>
              </div>
            ))}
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
      <AntdTable
        key={tableKey} // Force re-render on key change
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
            ? isRingiSelection
              ? {
                  type: "checkbox",
                  onChange: onSelectionChange,
                  getCheckboxProps: (record) => ({
                    disabled:
                      (selectedPlantId !== null &&
                        record.PlantId !== selectedPlantId) ||
                      record.RingiId ||
                      record.Status != REQUEST_STATUS.Completed ||
                      (record.IsReUseMaterial
                        ? record.ReUseScrapAmount === 0
                        : false) ||
                      record.ScrapAmount === 0,
                  }),
                  selections: false,
                }
              : {
                  type: "checkbox",
                  onChange: onExcelSelectionChange,
                  // getCheckboxProps: (record) => ({
                  //   disabled: record.Status != REQUEST_STATUS.Completed,
                  // }),
                  selections: false,
                }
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
                onChange={(value) => {
                  setPageSize(value);
                  setCurrentPage(1);
                }}
                options={pageSizeOptions}
              />
            </div>
          ),
        }}
      />

      {
        <Modal
          title={<>Ringi Purpose</>}
          maskClosable={false}
          open={visible}
          onCancel={() => setVisible(false)}
          footer={[
            <Button key="cancel" onClick={() => setVisible(false)}>
              Cancel
            </Button>,
            <Button
              key="submit"
              type="primary"
              onClick={handleFinalSubmit}
              disabled={comment.trim() === ""} // Disable if comment is empty
            >
              Generate
            </Button>,
          ]}
        >
          <Input.TextArea
            placeholder="Enter Ringi Purpose"
            rows={4}
            value={comment}
            onChange={(e) => setComment(e.target.value)}
            style={{ margin: "10px 0px 10px 0px" }}
          />
        </Modal>
      }

      <Spin spinning={ringiLoading || excelLoading} fullscreen />
    </>
  );
};

export default Table;
