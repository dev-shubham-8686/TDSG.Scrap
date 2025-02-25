import * as React from "react";
import Table from "../../table";
import { API_URL } from "../../../api/URLS";
import { Button } from "antd";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faEye } from "@fortawesome/free-solid-svg-icons";
import { ColumnsType } from "antd/es/table";
import { EXCEL_EXPORT_TYPES, STATUS_COLOUR_CLASS } from "../../../GLOBAL_CONSTANT";
import { displayRequestStatus } from "../../../utils/utility";
import { SearchOutlined } from "@ant-design/icons";
import ColumnFilter from "../../table/columnFilter";
import { useNavigate } from "react-router-dom";
import { AnyObject } from "antd/es/_util/type";

const MyApproveTab: React.FC = () => {
  const navigate = useNavigate();

  const handleView = (id: string): void => {
    navigate(`/form/view/${id}`, {
      state: {
        isApproverRequest: true,
      },
    });
  };

  const columns: ColumnsType<AnyObject> = [
    {
      title: "Scrap Ticket No",
      dataIndex: "ScrapTicketNo",
      key: "ScrapTicketNo",
      width: "15%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Requestor",
      dataIndex: "RequestBy",
      key: "RequestBy",
      width: "10%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Division",
      dataIndex: "DivisionName",
      key: "DivisionName",
      width: "10%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Department",
      dataIndex: "DepartmentName",
      key: "DepartmentName",
      width: "15%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Movement Type",
      dataIndex: "MovementTypeName",
      key: "MovementTypeName",
      width: "10%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Category",
      dataIndex: "CategoryName",
      key: "CategoryName",
      width: "10%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Sub Category",
      dataIndex: "SubCategoryName",
      key: "SubCategoryName",
      width: "10%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),
    },
    {
      title: "Status",
      dataIndex: "Status",
      key: "Status",
      width: "10%",
      sorter: true,
      filterDropdown: ColumnFilter,
      filterIcon: (filtered: boolean) => (
        <SearchOutlined style={{ color: filtered ? "#c50017" : undefined }} />
      ),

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
        </span>
      ),
    },
  ];
  return (
    <div>
      <Table url={API_URL.GetScrapMasterApproverList} columns={columns} excelType={EXCEL_EXPORT_TYPES.Second_Approvals} />
    </div>
  );
};

export default MyApproveTab;
