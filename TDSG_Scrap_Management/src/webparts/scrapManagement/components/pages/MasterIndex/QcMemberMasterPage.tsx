import React, { useState, useEffect } from "react";
import {
  Table,
  Button,
  Modal,
  Form,
  Checkbox,
  Select,
  //  Popconfirm
} from "antd";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faEdit, faEye } from "@fortawesome/free-solid-svg-icons";
import { UserContext } from "../../../context/userContext";
import { LeftCircleFilled } from "@ant-design/icons";
import { useNavigate } from "react-router-dom";
import displayjsx from "../../../utils/displayjsx";
import { useGetAppMaster } from "../../../api/query/getAppMaster";
import { useAddOrUpdateAppMaster } from "../../../api/command/addOrUpdateAppMaster";
import PageLayout from "../../pageLayout/PageLayout";

interface IMaster {
  Id: number;
  UserId?: number | null;
  PlantCodeId?: number | null;
  CreatedAt?: string | null;
  CreatedBy?: number | null;
  UpdatedBy?: number | null;
  UpdatedAt?: string | null;
  IsDeleted?: boolean | null;
  IsActive?: boolean | null;
}

const QcMemberMasterPage: React.FC = () => {
  const [data, setData] = useState<IMaster[]>([]);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const [modalVisible, setModalVisible] = useState(false);
  const [editingItem, setEditingItem] = useState<IMaster | null>(null);
  const [form] = Form.useForm();
  const user = React.useContext(UserContext);
  const [isViewMode, setIsViewMode] = useState<boolean>(false);
  const [category, setCategory] = useState([]);
  const [plantCodes, setPlantCodes] = useState([]);
  const mutation = useAddOrUpdateAppMaster();
  const mutationOfUseGetAppMaster = useGetAppMaster();

  const fetchData = () => {
    setLoading(true);
    mutationOfUseGetAppMaster
      .mutateAsync("QcMemberMaster")
      .then((response) => {
        setLoading(false);
        setData(response);
      })
      .catch(() => {
        void displayjsx.showErrorMsg("Error fetching data");
        setLoading(false);
      });

    mutationOfUseGetAppMaster
      .mutateAsync("AllEmployeeView")
      .then((response) => {
        setLoading(false);
        setCategory(response);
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
      // Update existing record

      mutation
        .mutateAsync({
          MasterName: "QcMemberMaster",
          data: {
            IsDeleted: values.IsDeleted,
            UserId: user?.employeeId,
            IsActive: values.IsActive,
            QcMemberMasterAddDto: {
              Id: editingItem.Id,
              UserId: values.UserId,
              PlantCodeId: values.PlantCodeId,
            },
          },
        })
        .then((response) => {
          let result = response.QcMemberMasterAddDto;

          if (result.Id == -1) {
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
      // Create new record
      mutation
        .mutateAsync({
          MasterName: "QcMemberMaster",
          data: {
            IsDeleted: values.IsDeleted,
            UserId: user?.employeeId,
            IsActive: values.IsActive,
            QcMemberMasterAddDto: {
              Id: 0,
              UserId: values.UserId,
              PlantCodeId: values.PlantCodeId,
            },
          },
        })
        .then((response) => {
          let result = response.QcMemberMasterAddDto;

          if (result.Id == -1) {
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

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    {
      title: "QC Member Name",
      dataIndex: "UserName",
      key: "UserName",
      sorter: (a: any, b: any) =>
        (a.UserName || "").localeCompare(b.UserName || ""),
    },
    {
      title: "PlantCode",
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
      <PageLayout title={"QC Member Master"}>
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
                pageSize: 10,
                showTotal: () => (
                  <div className="d-flex align-items-center gap-3">
                    <span style={{ marginRight: "auto" }}>
                      Total {data.length} items
                    </span>
                  </div>
                ),
              }}
            />
            <Modal
              title={editingItem ? "Edit Item" : "Add Item"}
              open={modalVisible}
              onCancel={() => setModalVisible(false)}
              onOk={() => !isViewMode && form.submit()}
              okButtonProps={{ disabled: isViewMode }}
            >
              <Form
                form={form}
                layout="vertical"
                onFinish={handleSave}
                initialValues={{
                  UserId: "",
                  PlantCodeId: "",
                  IsActive: true,
                }}
              >
                <Form.Item
                  name="UserId"
                  label="Employee"
                  rules={[{ required: true }]}
                >
                  <Select
                    placeholder="Select an Employee"
                    disabled={isViewMode}
                    showSearch
                    optionFilterProp="label"
                    options={category.map((sec: any) => ({
                      label: sec.EmployeeName,
                      value: sec.EmployeeID,
                    }))}
                  />
                </Form.Item>
                <Form.Item
                  name="PlantCodeId"
                  label="Plant Code"
                  rules={[{ required: true }]}
                >
                  <Select
                    placeholder="Select an PlantCode"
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

export default QcMemberMasterPage;
