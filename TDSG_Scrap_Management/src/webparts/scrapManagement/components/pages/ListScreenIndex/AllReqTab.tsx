import { ColumnsType } from "antd/es/table";
import * as React from "react";
import { Button, Spin } from "antd";
import { SearchOutlined } from "@ant-design/icons";
import {
  faEye,
  faFileExcel,
  faFilePdf,
  faTrash,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useNavigate } from "react-router-dom";
import { REQUEST_STATUS, STATUS_COLOUR_CLASS } from "../../../GLOBAL_CONSTANT";
import { displayRequestStatus } from "../../../utils/utility";
import { API_URL } from "../../../api/URLS";
import ColumnFilter from "../../table/columnFilter";
import { AnyObject } from "antd/es/_util/type";
import Table from "../../table";
import { UserContext } from "../../../context/userContext";
import { downloadPDF } from "../../../api/utility/utility";
import displayjsx from "../../../utils/displayjsx";
import { useGetExportToPdf } from "../../../api/query/getExportToPdf";

const AllReqTab: React.FC = () => {
  const navigate = useNavigate();
  const user = React.useContext(UserContext);
  const [loading, setLoading] = React.useState<boolean>(false);
  const useGetExportToPdfMutation = useGetExportToPdf();

  const handleView = (id: string): void => {
    navigate(`/form/view/${id}`, {
      state: {
        isFromAllRequest: true,
      },
    });
  };

  // const handleEdit = (id: string): void => {
  //   navigate(`/form/edit/${id}`, {
  //     state: {
  //       isFromAllRequest: true,
  //     },
  //   });
  // };

  const handlePdf = (id: string, no: string): void => {
    setLoading(true);
    useGetExportToPdfMutation
      .mutateAsync(id)
      .then((data) => {
        setLoading(false);
        downloadPDF(data.Data, no);
        void displayjsx.showSuccess("PDF downloaded successfully.");
      })
      .catch((err) => {
        setLoading(false);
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
          {
            <Button
              title="View"
              className="action-btn"
              icon={<FontAwesomeIcon title="View" icon={faEye} />}
              onClick={() => handleView(record.ScrapId)}
            />
          }
          {/* {user?.isAdmin && (
            <Button
              title="Edit"
              className="action-btn"
              icon={<FontAwesomeIcon title="Edit" icon={faEdit} />}
              onClick={() => handleEdit(record.ScrapId)}
            />
          )} */}
          {(record.Status == REQUEST_STATUS.Closed ||
            record.Status == REQUEST_STATUS.Completed ||
            record.Status == REQUEST_STATUS.Approved) && (
            <Button
              title="Export To Excel"
              className="action-btn"
              icon={
                <FontAwesomeIcon title="Export To Excel" icon={faFileExcel} />
              }
            />
          )}
          {(record.Status == REQUEST_STATUS.Closed ||
            record.Status == REQUEST_STATUS.Completed ||
            record.Status == REQUEST_STATUS.Approved) && (
            <Button
              title="PDF"
              className="action-btn"
              icon={<FontAwesomeIcon title="PDF" icon={faFilePdf} />}
              onClick={() => handlePdf(record.ScrapId, record.ScrapTicketNo)}
            />
          )}
          {user?.isAdmin &&
            !(
              record.Status == REQUEST_STATUS.Closed ||
              record.Status == REQUEST_STATUS.Approved ||
              record.Status == REQUEST_STATUS.Completed
            ) && (
              <Button
                title="Delete"
                className="action-btn"
                icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
              />
            )}
        </span>
      ),
    },
  ];

  const handleSelectionChange = (selectedIds: number[]) => {
    console.log("Selected Row IDs:", selectedIds);
  };
  
  return (
    <div>
      <Table url={API_URL.GetScrapMasterList} columns={columns} excelType="3" rowKey="ScrapId"
       onRowSelectionChange={handleSelectionChange} />

      <Spin spinning={loading} fullscreen />
    </div>
  );
};

export default AllReqTab;
