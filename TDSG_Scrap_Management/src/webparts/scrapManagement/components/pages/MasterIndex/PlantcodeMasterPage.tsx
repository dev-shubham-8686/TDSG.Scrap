import React, { useState, useEffect } from "react";
import {
  Table,
  Button,
  Modal,
  Form,
  Input,
  Checkbox,
  //  Popconfirm
} from "antd";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faEdit,
  faEye,
  //faTrash
} from "@fortawesome/free-solid-svg-icons";
//import dayjs from "dayjs";
import { UserContext } from "../../../context/userContext";
import {
  //CloseOutlined,
  LeftCircleFilled,
  //SearchOutlined,
} from "@ant-design/icons";
import { useNavigate } from "react-router-dom";
import displayjsx from "../../../utils/displayjsx";
import { useGetAppMaster } from "../../../api/query/getAppMaster";
import { useAddOrUpdateAppMaster } from "../../../api/command/addOrUpdateAppMaster";
import PageLayout from "../../pageLayout/PageLayout";

interface IMaster {
  PlantCodeId: number;
  PlantCodeName?: string | null;
  PlantCode?: string | null;
  CreatedAt?: string | null;
  CreatedBy?: number | null;
  UpdatedBy?: number | null;
  UpdatedAt?: string | null;
  IsDeleted?: boolean | null;
}

const PlantcodeMasterPage: React.FC = () => {
  const [data, setData] = useState<IMaster[]>([]);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const [modalVisible, setModalVisible] = useState(false);
  const [editingItem, setEditingItem] = useState<IMaster | null>(null);
  const [form] = Form.useForm();
  const user = React.useContext(UserContext);
  const [isViewMode, setIsViewMode] = useState<boolean>(false);

  const mutation = useAddOrUpdateAppMaster();
  const mutationOfUseGetAppMaster = useGetAppMaster();

  const fetchData = () => {
    setLoading(true);
    mutationOfUseGetAppMaster
      .mutateAsync("PlantCodeMaster")
      .then((response) => {
        setLoading(false);
        setData(response.PlantCodeMasterView);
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
    setIsViewMode(true); // Set to true for view mode
    setModalVisible(true);
    form.setFieldsValue(record);
  };

  const handleSave = (values: IMaster) => {
    if (editingItem) {
      // Update existing record

      mutation
        .mutateAsync({
          MasterName: "PlantCodeMaster",
          data: {
            IsDeleted: values.IsDeleted,
            UserId: user?.employeeId,
            PlantCodeMasterAddDto: {
              PlantCodeId: editingItem.PlantCodeId,
              PlantCodeName: values.PlantCodeName,
              PlantCode: values.PlantCode,
            },
          },
        })
        .then((response) => {
          let result = response.PlantCodeMasterAddDto;

          if (result.PlantCodeId == -1) {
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
          MasterName: "PlantCodeMaster",
          data: {
            IsDeleted: values.IsDeleted,
            UserId: user?.employeeId,
            PlantCodeMasterAddDto: {
              PlantCodeId: 0,
              PlantCodeName: values.PlantCodeName,
              PlantCode: values.PlantCode,
            },
          },
        })
        .then((response) => {
          let result = response.PlantCodeMasterAddDto;

          if (result.PlantCodeId == -1) {
            void displayjsx.showInfo("Duplicate record found");
            return false;
          }

          void displayjsx.showSuccess("Record created successfully");
          //message.success("Record updated successfully");
          fetchData();
          setModalVisible(false);
        })
        .catch(() => {
          void displayjsx.showErrorMsg("Failed to create record");
          // message.error("Failed to update record");
        });
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    {
      title: "PlantCode Name",
      dataIndex: "PlantCodeName",
      key: "PlantCodeName",
      sorter: (a: any, b: any) =>
        a.PlantCodeName.localeCompare(b.PlantCodeName),
    },
    {
      title: "PlantCode",
      dataIndex: "PlantCode",
      key: "PlantCode",
      sorter: (a: any, b: any) => a.PlantCode.localeCompare(b.PlantCode),
    },
    {
      title: "Is Deleted",
      dataIndex: "IsDeleted",
      key: "IsDeleted",
      render: (IsDeleted: boolean) => (IsDeleted ? "Yes" : "No"), // Display Yes/No for IsActive
      sorter: (a: any, b: any) => a.IsDeleted - b.IsDeleted,
    },
    // {
    //   title: "Created Date",
    //   dataIndex: "CreatedDate",
    //   key: "CreatedDate",
    //   render: (CreatedDate: string) => (
    //     <span>
    //       {CreatedDate ? dayjs(CreatedDate).format("DD-MM-YYYY") : ""}
    //     </span>
    //   ),
    //   sorter: (a: any, b: any) =>
    //     dayjs(a.CreatedDate).unix() - dayjs(b.CreatedDate).unix(),
    // },
    // {
    //   title: "Created By",
    //   dataIndex: "UserName",
    //   key: "UserName",
    // },
    // {
    //   title: "Modified Date",
    //   dataIndex: "ModifiedDate",
    //   key: "ModifiedDate",
    //   render: (ModifiedDate: string) => (
    //     <span>
    //       {ModifiedDate ? dayjs(ModifiedDate).format("DD-MM-YYYY") : ""}
    //     </span>
    //   ),
    //   sorter: (a: any, b: any) =>
    //     dayjs(a.ModifiedDate).unix() - dayjs(b.ModifiedDate).unix(),
    // },
    // {
    //   title: "Modified By",
    //   dataIndex: "UpdatedUserName",
    //   key: "UpdatedUserName",
    // },
    {
      title: "Actions",
      key: "actions",
      render: (text: any, record: IMaster) => (
        <span className="action-cell">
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
          {/* <Popconfirm
            title="Are you sure to delete this record?"
            onConfirm={() => handleDelete(record.EquipmentId!)}
            okText="Yes"
            cancelText="No"
          >
            <Button
              title="Delete"
              className="action-btn"
              icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
              //onClick={() => handleDelete(record.EquipmentId)}
            />
          </Popconfirm> */}
        </span>
      ),
    },
  ];

  return (
    <div>
      <PageLayout title={"Plant Code Master"}>
        <div>
          <div className="p-4"></div>
          <div className="flex justify-between items-center mb-3">
            <Button
              type="primary"
              icon={<LeftCircleFilled />}
              onClick={() => navigate(`/masterlist`)}
              className="whitespace-nowrap"
            >
              BACK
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
                PlantCodeName: "",
                PlantCode: "",
                IsDeleted: false,
              }}
            >
              <Form.Item
                name="PlantCodeName"
                label="PlantCode Name"
                rules={[
                  { required: true, message: "Please enter PlantCode Name" },
                ]}
              >
                <Input type="text" disabled={isViewMode} />
              </Form.Item>
              <Form.Item
                name="PlantCode"
                label="PlantCode"
                rules={[{ required: true, message: "Please enter PlantCode" }]}
              >
                <Input type="text" disabled={isViewMode} />
              </Form.Item>
              <div
                style={{ display: "flex", alignItems: "center", gap: "16px" }}
              >
                <Form.Item
                  name="IsDeleted"
                  valuePropName="checked"
                  style={{ marginBottom: 0 }}
                >
                  <Checkbox disabled={isViewMode}>Is Deleted</Checkbox>
                </Form.Item>
              </div>
            </Form>
          </Modal>
        </div>
      </PageLayout>
    </div>
  );
};

export default PlantcodeMasterPage;
