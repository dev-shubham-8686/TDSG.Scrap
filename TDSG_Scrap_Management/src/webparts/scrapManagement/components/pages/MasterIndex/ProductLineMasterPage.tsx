import React, { useState, useEffect, useCallback } from "react";
import { Table, Button, Modal, Form, Input, Checkbox, Select } from "antd";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faEdit, faEye } from "@fortawesome/free-solid-svg-icons";
import { UserContext } from "../../../context/userContext";
import { LeftCircleFilled } from "@ant-design/icons";
import { useNavigate } from "react-router-dom";
import displayjsx from "../../../utils/displayjsx";
import { useGetAppMaster } from "../../../api/query/getAppMaster";
import { useAddOrUpdateAppMaster } from "../../../api/command/addOrUpdateAppMaster";
import PageLayout from "../../pageLayout/PageLayout";
import dayjs from "dayjs";
import { DefaultOptionType } from "antd/es/select";

interface IMaster {
  ProductLineId: number;
  ProductLineName?: string | null;
  ProductLineCode?: string | null;
  PlantCodeId?: number | null;
  CreatedAt?: string | null;
  CreatedBy?: number | null;
  UpdatedBy?: number | null;
  UpdatedAt?: string | null;
  IsDeleted?: boolean | null;
  IsActive?: boolean | null;
}

const DEFAULT_PAGE_SIZE = 10;
export const pageSizeOptions: DefaultOptionType[] = [
  { label: "10 / page", value: 10 },
  { label: "20 / page", value: 20 },
  { label: "50 / page", value: 50 },
  { label: "100 / page", value: 100 },
];

const ProductLineMasterPage: React.FC = () => {
  const [data, setData] = useState<IMaster[]>([]);
  const [loading, setLoading] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [pageSize, setPageSize] = useState(DEFAULT_PAGE_SIZE);
  const navigate = useNavigate();
  const [modalVisible, setModalVisible] = useState(false);
  const [editingItem, setEditingItem] = useState<IMaster | null>(null);
  const [form] = Form.useForm();
  const user = React.useContext(UserContext);
  const [isViewMode, setIsViewMode] = useState<boolean>(false);
  const [plantCodes, setPlantCodes] = useState([]);
  const mutation = useAddOrUpdateAppMaster();
  const mutationOfUseGetAppMaster = useGetAppMaster();

  const fetchData = () => {
    setLoading(true);
    mutationOfUseGetAppMaster
      .mutateAsync("ProductLineMaster")
      .then((response) => {
        setLoading(false);
        setData(response);
      })
      .catch(() => {
        void displayjsx.showErrorMsg("Error fetching data");
        setLoading(false);
      });

    mutationOfUseGetAppMaster
      .mutateAsync("PlantCodeMaster")
      .then((response) => {
        setLoading(false);
        setPlantCodes(response);
      })
      .catch(() => {
        void displayjsx.showErrorMsg("Error fetching data");
        setLoading(false);
      });
  };

  const handleAdd = () => {
    setEditingItem(null);
    setIsViewMode(false);
    setModalVisible(true);
    form.resetFields();
  };

  const handleEdit = (record: IMaster) => {
    setEditingItem(null);
    setIsViewMode(false);
    setEditingItem(record);
    setModalVisible(true);
    form.setFieldsValue(record);
  };

  const handleView = (record: IMaster) => {
    setEditingItem(null);
    setEditingItem(record);
    setIsViewMode(true);
    setModalVisible(true);
    form.setFieldsValue(record);
  };

  const handleSave = (values: IMaster) => {
    if (editingItem) {
      mutation
        .mutateAsync({
          MasterName: "ProductLineMaster",
          data: {
            IsDeleted: values.IsDeleted,
            UserId: user?.employeeId,
            IsActive: values.IsActive,
            ProductLineMasterAddDto: {
              ProductLineId: editingItem.ProductLineId,
              ProductLineName: values.ProductLineName?.trim(),
              ProductLineCode: values.ProductLineCode?.trim(),
              PlantCodeId: values.PlantCodeId,
            },
          },
        })
        .then((response) => {
          let result = response.ProductLineMasterAddDto;

          if (result.ProductLineId == -1) {
            void displayjsx.showInfo("Duplicate record found");
            return false;
          }

          void displayjsx.showSuccess("Record updated successfully");
          fetchData();
          setModalVisible(false);
        })
        .catch(() => {
          void displayjsx.showErrorMsg("Failed to update record");
        });
    } else {
      mutation
        .mutateAsync({
          MasterName: "ProductLineMaster",
          data: {
            IsDeleted: values.IsDeleted,
            UserId: user?.employeeId,
            IsActive: values.IsActive,
            ProductLineMasterAddDto: {
              ProductLineId: 0,
              ProductLineName: values.ProductLineName?.trim(),
              ProductLineCode: values.ProductLineCode?.trim(),
              PlantCodeId: values.PlantCodeId,
            },
          },
        })
        .then((response) => {
          let result = response.ProductLineMasterAddDto;

          if (result.ProductLineId == -1) {
            void displayjsx.showInfo("Duplicate record found");
            return false;
          }

          void displayjsx.showSuccess("Record created successfully");
          fetchData();
          setModalVisible(false);
        })
        .catch(() => {
          void displayjsx.showErrorMsg("Failed to create record");
        });
    }
  };

  const onPaginationChange = useCallback((page: number, pageSize: number) => {
    setCurrentPage(page);
    setPageSize(pageSize);
  }, []);

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    {
      title: "ProductLine Name",
      dataIndex: "ProductLineName",
      key: "ProductLineName",
      sorter: (a: any, b: any) =>
        (a.ProductLineName || "").localeCompare(b.ProductLineName || ""),
    },
    {
      title: "ProductLineCode",
      dataIndex: "ProductLineCode",
      key: "ProductLineCode",
      sorter: (a: any, b: any) =>
        (a.ProductLineCode || "").localeCompare(b.ProductLineCode || ""),
    },
    {
      title: "Plant Code",
      dataIndex: "PlantCode",
      key: "PlantCode",
      sorter: (a: any, b: any) =>
        (a.PlantCode || "").localeCompare(b.PlantCode || ""),
    },
    {
      title: "Is Active",
      dataIndex: "IsActive",
      key: "IsActive",
      render: (IsActive: boolean) => (IsActive ? "Yes" : "No"), // Display Yes/No for IsActive
      sorter: (a: any, b: any) => a.IsActive - b.IsActive,
    },
    {
      title: "Created Date",
      dataIndex: "CreatedAt",
      key: "CreatedAt",
      render: (CreatedAt: string) => (
        <span>{CreatedAt ? dayjs(CreatedAt).format("DD-MM-YYYY") : ""}</span>
      ),
      sorter: (a: any, b: any) => {
        const dateA = a.CreatedAt ? dayjs(a.CreatedAt).unix() : 0;
        const dateB = b.CreatedAt ? dayjs(b.CreatedAt).unix() : 0;
        return dateA - dateB;
      },
    },
    {
      title: "Created By",
      dataIndex: "UserName",
      key: "UserName",
      sorter: (a: any, b: any) =>
        (a.UserName || "").localeCompare(b.UserName || ""),
    },
    {
      title: "Modified Date",
      dataIndex: "UpdatedAt",
      key: "UpdatedAt",
      render: (UpdatedAt: string) => (
        <span>{UpdatedAt ? dayjs(UpdatedAt).format("DD-MM-YYYY") : ""}</span>
      ),
      sorter: (a: any, b: any) => {
        const dateA = a.UpdatedAt ? dayjs(a.UpdatedAt).unix() : 0;
        const dateB = b.UpdatedAt ? dayjs(b.UpdatedAt).unix() : 0;
        return dateA - dateB;
      },
    },
    {
      title: "Modified By",
      dataIndex: "UpdatedUserName",
      key: "UpdatedUserName",
      sorter: (a: any, b: any) =>
        (a.UpdatedUserName || "").localeCompare(b.UpdatedUserName || ""),
    },
    {
      title: "Actions",
      key: "actions",
      render: (text: any, record: IMaster) => (
        <span>
          <Button
            title="View"
            className="action-btn"
            icon={<FontAwesomeIcon title="View" icon={faEye} />}
            onClick={() => handleView(record)}
          />

          <Button
            title="Edit"
            className="action-btn"
            icon={<FontAwesomeIcon title="Edit" icon={faEdit} />}
            onClick={() => handleEdit(record)}
          />
        </span>
      ),
    },
  ];

  return (
    <div>
      <PageLayout title={"ProductLineCode Master"}>
        <div>
          <div className="p-4">
            <div className="flex justify-between items-center mb-3">
              <Button
                icon={<LeftCircleFilled />}
                className="back-button"
                type="text"
                onClick={() => navigate(`/masterlist`)}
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
              <Button type="primary" onClick={handleAdd}>
                Add New
              </Button>
            </div>
            <Table
              columns={columns}
              dataSource={data}
              rowKey="id"
              loading={loading}
              pagination={{
                current: currentPage,
                pageSize: pageSize,
                total: data?.length,
                showSizeChanger: false,
                onChange: onPaginationChange,
                showTotal: (total, range) => (
                  <div
                    style={{
                      display: "flex",
                      justifyContent: "space-between",
                      alignItems: "center",
                      padding: "0 16px", // Optional horizontal padding
                      gap: 16, // Ensures space between elements
                    }}
                  >
                    <span style={{ flex: 1 }}>
                      Showing {range[0]}–{range[1]} of {total} items
                    </span>
                    <Select
                      style={{ width: 120 }}
                      value={pageSize}
                      onChange={(value) => setPageSize(value)}
                      options={pageSizeOptions}
                    />
                  </div>
                ),
              }}
            />
            <Modal
              title={
                isViewMode
                  ? "View ProductLine"
                  : editingItem
                  ? "Edit ProductLine"
                  : "Add ProductLine"
              }
              open={modalVisible}
              onCancel={() => setModalVisible(false)}
              onOk={() => !isViewMode && form.submit()}
              okButtonProps={{ disabled: isViewMode }}
              okText="Save"
              maskClosable={false}
            >
              <Form
                form={form}
                layout="vertical"
                onFinish={handleSave}
                initialValues={{
                  ProductLineName: "",
                  ProductLineCode: "",
                  IsActive: true,
                }}
              >
                <Form.Item
                  name="ProductLineName"
                  label="ProductLine Name"
                  rules={[
                    {
                      required: true,
                      message: "Please enter ProductLine name",
                    },
                  ]}
                >
                  <Input
                    type="text"
                    disabled={isViewMode}
                    maxLength={100}
                    showCount
                  />
                </Form.Item>
                <Form.Item
                  name="ProductLineCode"
                  label="ProductLineCode"
                  rules={[
                    {
                      required: true,
                      max: 100,
                    },
                  ]}
                >
                  <Input type="text" disabled={isViewMode} />
                </Form.Item>
                <Form.Item
                  name="PlantCodeId"
                  label="Plant Code"
                  rules={[
                    { required: true, message: "Please select a PlantCode" },
                  ]}
                >
                  <Select
                    placeholder="Select a PlantCode"
                    disabled={isViewMode}
                    showSearch
                    optionFilterProp="label"
                    options={plantCodes.map((sec: any) => ({
                      label: sec.PlantCode,
                      value: sec.PlantCodeId,
                    }))}
                  />
                </Form.Item>
                <div
                  style={{ display: "flex", alignItems: "center", gap: "16px" }}
                >
                  <Form.Item
                    name="IsActive"
                    valuePropName="checked"
                    style={{ marginBottom: 0 }}
                  >
                    <Checkbox disabled={isViewMode}>Is Active</Checkbox>
                  </Form.Item>
                </div>
              </Form>
            </Modal>
          </div>
        </div>
      </PageLayout>
    </div>
  );
};

export default ProductLineMasterPage;
