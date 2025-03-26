import { ColumnsType } from "antd/es/table";
import * as React from "react";
import { Button, Spin } from "antd";
import { SearchOutlined } from "@ant-design/icons";
import {
  faCheckDouble,
  faEye,
  faFileExcel,
  faFilePdf,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useNavigate } from "react-router-dom";
import {
  EXCEL_EXPORT_TYPES,
  REQUEST_STATUS,
  STATUS_COLOUR_CLASS,
} from "../../../GLOBAL_CONSTANT";
import { displayRequestStatus } from "../../../utils/utility";
import { API_URL } from "../../../api/URLS";
import ColumnFilter from "../../table/columnFilter";
import { AnyObject } from "antd/es/_util/type";
import Table from "../../table";
import { downloadExcelFile, downloadPDF } from "../../../api/utility/utility";
import displayjsx from "../../../utils/displayjsx";
import { useGetExportToPdf } from "../../../api/query/getExportToPdf";
import { UserContext } from "../../../context/userContext";
import { useGetExportToExcelSingle } from "../../../api/query/getExportToExcelSingle";
import { HelperMessages } from "../../../utils/helper";
// Define props type
interface AllReqTabProps {}

const AllReqTab: React.FC<AllReqTabProps> = () => {
  const navigate = useNavigate();
  const user = React.useContext(UserContext);
  const [loading, setLoading] = React.useState<boolean>(false);
  const useGetExportToPdfMutation = useGetExportToPdf();
  const useGetExportToExcelSingleMutation = useGetExportToExcelSingle();

  const handleView = (id: string): void => {
    navigate(`/form/view/${id}`, {
      state: {
        isFromAllRequest: true,
      },
    });
  };

  const handlePdf = (id: string, no: string): void => {
    setLoading(true);
    useGetExportToPdfMutation
      .mutateAsync(id)
      .then((data) => {
        setLoading(false);
        downloadPDF(data.Data, no);
        void displayjsx.showSuccess(HelperMessages.PdfExportMsg);
      })
      .catch((err) => {
        setLoading(false);
      });
  };

  const handleExportToExcelSingle = (id: string, no: string): void => {
    setLoading(true);
    useGetExportToExcelSingleMutation
      .mutateAsync(id)
      .then((data) => {
        setLoading(false);
        downloadExcelFile(data.Data, no);
        void displayjsx.showSuccess(HelperMessages.ExcelExportMsg);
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
      render: (ScrapTicketNo, record) => (
        <span>
          {record.RingiId ? (
            <FontAwesomeIcon
              title="Ringi Generated"
              icon={faCheckDouble}
              style={{ color: "green" }}
            />
          ) : (
            <span>&nbsp;&nbsp;&nbsp;</span>
          )}
          {" " + ScrapTicketNo}
        </span>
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
      width: "15%",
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
      width: "15%",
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
      width: "10%",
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
          {(record.Status == REQUEST_STATUS.Closed ||
            record.Status == REQUEST_STATUS.Completed ||
            record.Status == REQUEST_STATUS.Approved) && (
            <Button
              title="Export To Excel"
              className="action-btn"
              icon={
                <FontAwesomeIcon title="Export To Excel" icon={faFileExcel} />
              }
              onClick={() =>
                handleExportToExcelSingle(record.ScrapId, record.ScrapTicketNo)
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
        </span>
      ),
    },
  ];

  const handleSelectionChange = (selectedIds: number[]) => {
    //
  };

  return (
    <div>
      <Table
        url={API_URL.GetScrapMasterList}
        columns={columns}
        excelType={EXCEL_EXPORT_TYPES.Third_AllRequests}
        rowKey="ScrapId"
        onRowSelectionChange={handleSelectionChange ?? undefined}
        showRingi={true}
        isFromIGTeam={user?.isFromIGTeam ?? false}
      />

      <Spin spinning={loading} fullscreen />
    </div>
  );
};

export default AllReqTab;
