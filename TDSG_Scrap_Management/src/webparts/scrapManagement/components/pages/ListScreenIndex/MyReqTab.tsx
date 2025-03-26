import { ColumnsType } from "antd/es/table";
import * as React from "react";
import { Button, Spin } from "antd";
import { SearchOutlined } from "@ant-design/icons";
import {
  faEdit,
  faEye,
  faFileExcel,
  faFilePdf,
  faTrash,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useNavigate } from "react-router-dom";
import { EXCEL_EXPORT_TYPES, REQUEST_STATUS, STATUS_COLOUR_CLASS } from "../../../GLOBAL_CONSTANT";
import { displayRequestStatus } from "../../../utils/utility";
import { API_URL } from "../../../api/URLS";
import ColumnFilter from "../../table/columnFilter";
import { AnyObject } from "antd/es/_util/type";
import Table from "../../table";
import { UserContext } from "../../../context/userContext";
import displayjsx from "../../../utils/displayjsx";
import { downloadExcelFile, downloadPDF } from "../../../api/utility/utility";
import { useGetExportToExcelSingle } from "../../../api/query/getExportToExcelSingle";
import { useGetExportToPdf } from "../../../api/query/getExportToPdf";
import DeleteModal from "../../common/deleteModal";
import { useScrapMasterDelete } from "../../../api/command/scrapMasterDelete";
import { HelperMessages } from "../../../utils/helper";

const MyReqTab: React.FC = () => {
  const navigate = useNavigate();
  const user = React.useContext(UserContext);
  const [loading, setLoading] = React.useState<boolean>(false);
  const useGetExportToExcelSingleMutation = useGetExportToExcelSingle();
  const useGetExportToPdfMutation = useGetExportToPdf();
  const useScrapMasterDeleteMutation = useScrapMasterDelete();
  const [refetchKey, setrefetchKey] = React.useState<number>(0);
  
  const handleView = (id: string): void => {
    navigate(`/form/view/${id}`, {
      state: {
        isFromMyRequest: true,
      },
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

  const handleEdit = (id: string): void => {
    navigate(`/form/edit/${id}`, {
      state: {
        isFromMyRequest: true,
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

  const handleDelete = async (id: string): Promise<void> => {
    const confirm = await DeleteModal("Are you sure you want to delete this scrap ticket?");
    if (confirm) {
      setLoading(true);
      useScrapMasterDeleteMutation.mutateAsync(id)
        .then(() => {
          setLoading(false);
          setrefetchKey((prevKey) => prevKey + 1);
          void displayjsx.showSuccess("Scrap ticket has been deleted.");
        })
        .catch((error) => {
          setLoading(false);
        });
    }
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
          <Button
            title="View"
            className="action-btn"
            icon={<FontAwesomeIcon title="View" icon={faEye} />}
            onClick={() => handleView(record.ScrapId)}
          />

          {(record.Status === REQUEST_STATUS.Draft ||
            record.Status === REQUEST_STATUS.UnderAmendment) &&
            record.CreatedBy == user?.employeeId && (
              <Button
                title="Edit"
                className="action-btn"
                icon={<FontAwesomeIcon title="Edit" icon={faEdit} />}
                onClick={() => handleEdit(record.ScrapId)}
              />
            )}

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

          {record.Status == REQUEST_STATUS.Draft &&
            record.CreatedBy == user?.employeeId && (
              <Button
                title="Delete"
                className="action-btn"
                icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
                onClick={() => handleDelete(record.ScrapId)}
              />
            )}
        </span>
      ),
    },
  ];

  return (
    <div>
      <Table
        url={API_URL.GetScrapMasterListByUser}
        columns={columns}
        excelType= {EXCEL_EXPORT_TYPES.First_MyRequests}
        refetchKey={refetchKey}
      />

      <Spin spinning={loading} fullscreen />
    </div>
  );
};

export default MyReqTab;
