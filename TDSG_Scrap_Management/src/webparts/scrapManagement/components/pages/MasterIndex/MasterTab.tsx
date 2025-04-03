import React from "react";
import { Table, Button, Row, Col } from "antd";
import { useNavigate } from "react-router-dom";
import { LeftCircleFilled } from "@ant-design/icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faEye } from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";

const MasterTab: React.FC = () => {
  const navigate = useNavigate();

  // Sample master table data
  const data = [
    {
      key: "1",
      moduleName: "Scrap",
      name: "Category Master",
      url: "/masterlist/category",
    },
    {
      key: "2",
      moduleName: "Scrap",
      name: "SubCategory Master",
      url: "/masterlist/subcategory",
    },
    {
      key: "3",
      moduleName: "Scrap",
      name: "MaterialType Master",
      url: "/masterlist/materialtype",
    },
    {
      key: "4",
      moduleName: "Scrap",
      name: "PlantCode Master",
      url: "/masterlist/plantcode",
    },
    {
      key: "5",
      moduleName: "Scrap",
      name: "SAP Master",
      url: "/masterlist/sap",
    },
    {
      key: "6",
      moduleName: "Scrap",
      name: "UOM Master",
      url: "/masterlist/uom",
    },
    {
      key: "7",
      moduleName: "Scrap",
      name: "MovementType Master",
      url: "/masterlist/movementtype",
    },
    {
      key: "8",
      moduleName: "Scrap",
      name: "ProductLine Master",
      url: "/masterlist/productline",
    },
    {
      key: "9",
      moduleName: "Scrap",
      name: "IG Member Master",
      url: "/masterlist/igMemberMaster",
    },
    {
      key: "10",
      moduleName: "Scrap",
      name: "QC Member Master",
      url: "/masterlist/qcMemberMaster",
    },
  ];

  // Columns for the table
  const columns = [
    {
      title: "Sr No.",
      dataIndex: "key",
      key: "key",
      width: "20%",
      sorter: true,
    },
    {
      title: "Module Name",
      dataIndex: "moduleName",
      key: "moduleName",
      width: "30%", // Set width for this column
      sorter: (a: any, b: any) => a.name.localeCompare(b.moduleName),
    },
    {
      title: "Master Table Name",
      dataIndex: "name",
      key: "name",
      width: "30%", // Set width for this column
      sorter: (a: any, b: any) => a.name.localeCompare(b.name),
    },
    {
      title: "Action",
      key: "action",
      width: "10%", // Set width for this column
      render: (_: any, record: any) => (
        <span>
          <Button
            style={{ marginLeft: "22px" }}
            title="View"
            className="action-btn"
            icon={<FontAwesomeIcon title="View" icon={faEye} />}
            onClick={() => {
              if (record.url) {
                navigate(record.url);
              } else {
                console.error("No URL specified for this record.");
              }
            }}
          />
        </span>
      ),
    },
  ];

  return (
    <div>
      <Row>
        <Col span={24}>
          <PageLayout title={"Master List"}>
            <div>
              <div className="p-4">
                <div className="flex justify-between items-center mb-3">
                  <Button
                    icon={<LeftCircleFilled />}
                    className="back-button"
                    type="text"
                    onClick={() => navigate(`/`)}
                    style={{
                      color: "#1E293B",
                      fontSize: "18px",
                      display: "flex",
                      alignItems: "center",
                      gap: "5px",
                    }}
                  >
                    Back
                  </Button>
                </div>
                <Table
                  columns={columns}
                  dataSource={data}
                  pagination={{
                    pageSize: 5,
                    showTotal: () => (
                      <div className="d-flex align-items-center gap-3">
                        <span style={{ marginRight: "auto" }}>
                          Total {data.length} items
                        </span>
                      </div>
                    ),
                  }}
                  rowKey="key"
                  bordered
                />
              </div>
            </div>
          </PageLayout>
        </Col>
      </Row>
    </div>
  );
};

export default MasterTab;
