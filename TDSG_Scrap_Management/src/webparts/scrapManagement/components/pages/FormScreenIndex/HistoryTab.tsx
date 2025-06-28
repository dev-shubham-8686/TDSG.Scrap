import React, { useEffect, useState } from "react";
import { Table, Tooltip } from "antd";
import { TablePaginationConfig } from "antd/es/table";
import {
  GetScrapHistroyData,
  useGetScrapHistroyData,
} from "../../../api/query/getScrapHistroyData";

interface IHistoryTab {
  ScrapId: string;
}

const HistoryTab: React.FC<IHistoryTab> = ({ ScrapId }) => {
  const [data, setData] = useState<GetScrapHistroyData[]>([]);
  const [loading, setLoading] = useState(false);
  const [pagination, setPagination] = useState<TablePaginationConfig>({
    current: 1,
    pageSize: 10,
    total: 0,
  });

  const useGetScrapHistroyDataMutation = useGetScrapHistroyData();

  const getActionTypeName = (action: string) => {
    if (action === "AskToAmend") return "Ask To Amend";
    if (action === "PullBack") return "Pull Back";
    return action;
  };

  const getStatusName = (status: string) => {
    if (status === "InReview") {
      return "In Review";
    }

    if (status === "UnderAmendment") {
      return "Under Amendment";
    }

    if (status === "AutoApproved") {
      return "Auto Approved";
    }

    if (status === "Pending") {
      return "";
    }

    return status;
  };

  const loadHistoryData = () => {
    setLoading(true);
    useGetScrapHistroyDataMutation
      .mutateAsync(ScrapId)
      .then((responseData) => {
        setData(responseData.Data);
        setPagination((prev) => ({
          ...prev,
          total: responseData.Data.length,
        }));
        setLoading(false);
      })
      .catch((error) => {
        setLoading(false);
      });
  };

  useEffect(() => {
    loadHistoryData();
  }, [ScrapId]);

  const handleTableChange = (newPagination: TablePaginationConfig) => {
    setPagination(newPagination);
  };

  const columns = [
    {
      title: "Action",
      dataIndex: "actionType",
      key: "actionType",
      width: "15%",
      render: (text: any) => <div>{getActionTypeName(text)}</div>,
    },
    {
      title: "Status",
      dataIndex: "status",
      key: "status",
      width: "15%",
      render: (text: string) => <div>{getStatusName(text)}</div>,
    },
    {
      title: "Comment",
      dataIndex: "comment",
      key: "comment",
      width: "25%",
      render: (text: string) => (
        <Tooltip title={text} placement="topLeft">
          <div>{text}</div>
        </Tooltip>
      ),
    },
    {
      title: "Action Taken By",
      dataIndex: "actionTakenBy",
      key: "actionTakenBy",
      width: "25%",
    },
    {
      title: "Action Taken DateTime",
      dataIndex: "actionTakenDateTime",
      key: "actionTakenDateTime",
      width: "20%",
    },
  ];

  return (
    <div>
      <Table
        columns={columns}
        dataSource={data}
        pagination={{
          ...pagination,
          showSizeChanger: true,
          pageSizeOptions: ["10", "20", "50"],
        }}
        loading={loading}
        rowKey="historyID"
        onChange={handleTableChange}
        className="w-full shadow-sm no-radius-table"
      />
    </div>
  );
};

export default HistoryTab;
