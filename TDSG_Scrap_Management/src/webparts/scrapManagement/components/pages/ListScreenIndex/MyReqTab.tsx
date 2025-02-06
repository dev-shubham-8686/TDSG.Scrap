import Table, { ColumnsType, TablePaginationConfig } from "antd/es/table";
import * as React from "react";
import { Button, Input, Modal, notification, Select, Spin } from "antd";
import { CloseOutlined, SearchOutlined } from "@ant-design/icons";
import {
  faCircleExclamation,
  faEdit,
  faEye,
  faFileExport,
  faRecycle,
  faTrash,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import ExportToExcel from "../../common/ExportToExcel";
import { useNavigate } from "react-router-dom";
import displayjsx from "../../../utils/displayjsx";
import { UserContext } from "../../../context/userContext";
import { useGetScrapMasterListByUser } from "../../../api/query/getScrapMasterListByUser";
import { STATUS_COLOUR_CLASS } from "../../../GLOBAL_CONSTANT";
import { displayRequestStatus } from "../../../utils/utility";
import { useScrapMasterDelete } from "../../../api/command/scrapMasterDelete";
import { useGetDivision } from "../../../api/query/getDivision";
import { useGetDepartment } from "../../../api/query/getDepartment";

const MyReqTab: React.FC = () => {
  const navigate = useNavigate();
  const [searchText, setSearchText] = React.useState<string>("");
  const [data, setData] = React.useState<any[]>([]);
  const [loading, setLoading] = React.useState(false);
  const exportRef = React.useRef<any>();
  const [searchColumn, setSearchColumn] = React.useState<string>("");
  const [pagination, setPagination] = React.useState<TablePaginationConfig>({
    current: 1,
    pageSize: 10,
    total: 0,
    showSizeChanger: true,
    pageSizeOptions: ["10", "20", "50", "100"],
  });
  const [sorter, setSorter] = React.useState({ order: "", orderBy: "" });
  const user = React.useContext(UserContext);
  console.log(user?.email);
  const [visible, setVisible] = React.useState(false);
  const [ringiLoading, setRingiLoading] = React.useState(false);
  const [comment, setComment] = React.useState("");
  const [ringiSrpId, setRingiSrpId] = React.useState("");
  const [selectedRowKeys, setSelectedRowKeys] = React.useState([]);
  const [divisionId, setDivisionId] = React.useState(null);
  const [departmentId, setDepartmentId] = React.useState(null);
  const [divisions, setDivisions] = React.useState([]);
  const [departments, setDepartments] = React.useState([]);

  const mutationOfUseGetScrapMasterListByUser = useGetScrapMasterListByUser();

  const loadData = React.useCallback((params: any) => {
    setLoading(true);
    mutationOfUseGetScrapMasterListByUser
      .mutateAsync({
        pagination: params.pagination,
        sorter: params.sorter,
        searchColumn: params.searchColumn,
        searchText: params.searchText,
        createdBy: user?.employeeId, // Pass the createdBy from user context
        DivisionID: params.divisionId,
        DepartmentID: params.departmentId,
      })
      .then((resultData) => {
        setLoading(false);
        setData(resultData); // Set the returned data
        setPagination({
          ...params.pagination,
          total: resultData.length > 0 ? resultData[0].totalCount : 0,
        });
      })
      .catch((error) => {
        setLoading(false);
        notification.error({
          message: "Failed to load data",
          description: error.message,
        });
      });
  }, []);

  React.useEffect(() => {
    loadData({
      pagination,
      sorter,
      searchText,
      searchColumn,
      divisionId,
      departmentId,
    });
  }, [
    pagination.current,
    pagination.pageSize,
    sorter.order,
    sorter.orderBy,
    searchText,
    searchColumn,
    divisionId,
    departmentId,
  ]);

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

  const clearFilters = () => {
    setSearchText("");
    setSearchColumn("");
    setDivisionId(null);
    setDepartmentId(null);
  };

  const handleTableChange = (
    pagination: TablePaginationConfig,
    filters: any,
    sorter: any
  ) => {
    setPagination(pagination);
    setSorter({
      order:
        sorter.order === "ascend"
          ? "ASC"
          : sorter.order === "descend"
          ? "DESC"
          : "",
      orderBy: sorter.field || "",
    });
  };

  const handleSearch = (): void => {
    loadData({ pagination, sorter, searchText, divisionId, departmentId });
  };

  const handleExportToExcel = (): void => {
    if (exportRef.current) {
      exportRef.current.openModal();
    }
  };

  const handleColumnSearch = (
    selectedKeys: any,
    confirm: any,
    dataIndex: string
  ) => {
    confirm();
    setSearchColumn(dataIndex);
    setSearchText(selectedKeys[0] || "");
  };

  const handleColumnReset = (clearFilters: any) => {
    clearFilters();
    setSearchColumn("");
    setSearchText("");
  };

  const handleView = (id: string): void => {
    navigate(`/form/view/${id}`, {
      state: {
        isFromMyRequest: true,
      },
    });
  };

  const handleEdit = (id: string): void => {
    navigate(`/form/edit/${id}`, {
      state: {
        isFromMyRequest: true,
      },
    });
  };

  const handleFinalSubmit = async () => {
    if (comment.length > 1000) {
      void displayjsx.showErrorMsg(
        "Comment length cannot exceed 1000 characters."
      );
      return; // Stop further execution if validation fails
    }
    setRingiLoading(true);
    try {
      // await technicalReopen(
      //   revTecId,
      //   user?.employeeId.toString() ?? "",
      //   comment
      // );
      console.log(ringiSrpId);
      void displayjsx.showSuccess("Revision added successfully.");
      window.location.reload(); // Reload the page after success
    } catch (error) {
      setRingiLoading(false);
    } finally {
      setRingiLoading(false);
    }
  };

  const showModal = () => setVisible(true);

  const handleAddRevision = (id: string): void => {
    setComment("");
    setRingiSrpId("");
    setRingiSrpId(id);
    showModal();
  };

  // Column-specific search filter
  const getColumnSearchProps = (
    dataIndex: string,
    placeholderString: string
  ) => ({
    filterDropdown: ({
      setSelectedKeys,
      selectedKeys,
      confirm,
      clearFilters,
    }: any) => (
      <div style={{ padding: 8 }}>
        <Input
          placeholder={`Search ${placeholderString}`}
          value={selectedKeys[0]}
          onChange={(e) =>
            setSelectedKeys(e.target.value ? [e.target.value] : [])
          }
          onPressEnter={() =>
            handleColumnSearch(selectedKeys, confirm, dataIndex)
          }
          style={{ marginBottom: 8, display: "block" }}
        />
        <Button
          type="primary"
          onClick={() => handleColumnSearch(selectedKeys, confirm, dataIndex)}
          icon={<SearchOutlined />}
          size="small"
          style={{ width: 90, marginRight: 2 }}
        >
          Search
        </Button>
        <Button
          onClick={() => handleColumnReset(clearFilters)}
          size="small"
          style={{ width: 90 }}
        >
          Reset
        </Button>
      </div>
    ),
    filterIcon: (filtered: boolean) => (
      <SearchOutlined style={{ color: filtered ? "#1890ff" : undefined }} />
    ),
    onFilterDropdownVisibleChange: (visible: boolean) => {
      if (visible) {
        setTimeout(
          () => document.getElementById(`search-${dataIndex}`)?.focus(),
          100
        );
      }
    },
  });

  const useScrapMasterDeleteMutation = useScrapMasterDelete();

  const handleDelete = (id: string): void => {
    useScrapMasterDeleteMutation
      .mutateAsync(id)
      .then(() => {
        loadData({ pagination, sorter });
        notification.success({
          message: "Successfully Deleted",
          description: "Scrap Ticket has been deleted.",
        });
      })
      .catch((error) => {
        notification.error({
          message: "Failed to delete",
          description: error.message,
        });
      });
  };

  const showDeleteConfirm = (id: string): void => {
    Modal.confirm({
      title: "Are you sure you want to delete this scrap ticket?",
      icon: (
        <FontAwesomeIcon
          icon={faCircleExclamation}
          style={{ marginRight: "10px", marginTop: "5px" }}
        />
      ),
      okText: "Yes",
      cancelText: "No",
      okType: "primary",
      okButtonProps: { className: "btn btn-primary save-btn" },
      cancelButtonProps: { className: "btn-outline-primary no-btn" },
      onOk: () => handleDelete(id),
    });
  };

  const columns: ColumnsType<any> = [
    {
      title: "Scrap Ticket No",
      dataIndex: "ScrapTicketNo",
      key: "ScrapTicketNo",
      width: "15%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("ScrapTicketNo", "Scrap Ticket No"),
    },
    {
      title: "Requestor",
      dataIndex: "RequestBy",
      key: "RequestBy",
      width: "10%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("RequestBy", "Requestor"),
    },
    {
      title: "Division",
      dataIndex: "DivisionName",
      key: "DivisionName",
      width: "10%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("DivisionName", "Division"),
    },
    {
      title: "Department",
      dataIndex: "DepartmentName",
      key: "DepartmentName",
      width: "15%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("DepartmentName", "Department"),
    },
    {
      title: "Movement Type",
      dataIndex: "MovementTypeName",
      key: "MovementTypeName",
      width: "10%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("MovementTypeName", "MovementType"),
    },
    {
      title: "Category",
      dataIndex: "CategoryName",
      key: "CategoryName",
      width: "10%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("CategoryName", "Category"),
    },
    {
      title: "Sub Category",
      dataIndex: "SubCategoryName",
      key: "SubCategoryName",
      width: "10%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("SubCategoryName", "Category"),
    },
    {
      title: "Status",
      dataIndex: "Status",
      key: "Status",
      width: "10%",
      sorter: true,
      sortDirections: ["ascend", "descend"],
      ...getColumnSearchProps("Status", "Status"),
      render: (text) => (
        <span
          className={`status-badge status-badge-${
            STATUS_COLOUR_CLASS[text] ?? ""
          }`}
        >
          {displayRequestStatus(text ?? "-")}
        </span>
      ),
    },
    {
      title: "Action",
      key: "action",
      className: "text-center",
      sorter: false,
      width: "20%",
      render: (_, record) => (
        <span className="action-cell">
          <Button
            title="View"
            className="action-btn"
            icon={<FontAwesomeIcon title="View" icon={faEye} />}
            onClick={() => handleView(record.ScrapId)}
          />

          <Button
            title="Edit"
            className="action-btn"
            icon={<FontAwesomeIcon title="Edit" icon={faEdit} />}
            onClick={() => handleEdit(record.ScrapId)}
          />

          <Button
            title="Delete"
            className="action-btn"
            icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
            onClick={() => showDeleteConfirm(record.ScrapId)}
          />
        </span>
      ),
    },
  ];
  const rowSelection = {
    selectedRowKeys,
    onChange: (newSelectedRowKeys: any) => {
      setSelectedRowKeys(newSelectedRowKeys);
      console.log("Selected Row Keys:", newSelectedRowKeys);
    },
  };
  return (
    <div>
      <div className="flex justify-between items-center mb-3">
        <div className="flex gap-3 items-center">
          <div style={{ position: "relative", display: "inline-block" }}>
            <Input
              type="text"
              placeholder="Search Here"
              value={searchText}
              onChange={(e) => {
                setSearchText(e.target.value);
                setSearchColumn("");
              }}
              style={{ width: "300px" }}
            />
            {searchText && (
              <CloseOutlined
                onClick={clearFilters}
                className="text-gray-400 cursor-pointer"
                style={{
                  position: "absolute",
                  right: "10px",
                  top: "50%",
                  transform: "translateY(-50%)",
                }}
              />
            )}
          </div>

          <Select
            placeholder="Select Division"
            value={divisionId}
            onChange={(value) => setDivisionId(value)}
            style={{ width: "200px" }}
            allowClear
            options={divisions.map((div: any) => ({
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
            options={departments.map((dept: any) => ({
              value: dept.DepartmentID,
              label: dept.Name,
            }))}
          />

          <Button
            type="primary"
            icon={<SearchOutlined />}
            onClick={() => handleSearch}
            className="whitespace-nowrap"
          >
            Search
          </Button>

          <Button onClick={clearFilters} type="primary">
            Clear
          </Button>
        </div>

        <div>
          <Button
            type="primary"
            style={{ marginRight: "10px" }}
            onClick={() => handleAddRevision("1")}
          >
            <FontAwesomeIcon title="View" icon={faRecycle} className="me-1" />
            Generate Ringi
          </Button>

          {/* Export to Excel button */}
          <Button type="primary" onClick={handleExportToExcel}>
            <FontAwesomeIcon
              title="View"
              icon={faFileExport}
              className="me-1"
            />
            Export to Excel
          </Button>
          <ExportToExcel ref={exportRef} type={"2"} />
        </div>
      </div>
      <Table
        rowSelection={rowSelection}
        columns={columns}
        dataSource={data}
        pagination={{
          ...pagination,
          showTotal: (total, range) => (
            <div className="d-flex align-items-center gap-3">
              <span style={{ marginRight: "auto" }}>
                Showing {range[0]}-{range[1]} of {total} items
              </span>
            </div>
          ),
        }}
        loading={loading}
        onChange={handleTableChange}
        rowKey="ScrapId"
        scroll={{ x: "max-content", y: "300px" }}
        className="no-radius-table dashboard-table"
      />
      <Spin spinning={ringiLoading} fullscreen />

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
    </div>
  );
};

export default MyReqTab;
