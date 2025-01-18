import React, { useState } from "react";
import {
  Form,
  Input,
  Select,
  Switch,
  Row,
  Col,
  Upload,
  Button,
  Table,
  Spin,
  InputNumber,
  Modal,
} from "antd";
import { UploadOutlined } from "@ant-design/icons";
const { Option } = Select;
import { v4 as uuidv4 } from "uuid"; // For generating unique IDs
import {
  faCircleExclamation,
  faTrash,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { UserContext } from "../../../context/userContext";
import useScrapMasterSelection from "../../../api/query/useGetScrapMasterSelection";
import { previewFile } from "../../../api/fileUploadApi";
import { DOCUMENT_LIBRARIES } from "../../../GLOBAL_CONSTANT";
import { deleteScrapDetails } from "../../../api/command/deleteScrapDetails";
import displayjsx from "../../../utils/displayjsx";

const ScrapTicketForm: React.FC<any> = ({
  form,
  scrapDetails,
  setScrapDetails,
  // scrapDetailv2,
  // setScrapDetailsv2,
  isEditMode,
  isViewMode,
  onFinish,
  handleUpload,
  handleRemove,
  fileList,
  intialFolderName,
  id,
  categoryEvent,
}) => {
  const { data: masters, isLoading: mastersIsLoading } =
    useScrapMasterSelection();
  const user = React.useContext(UserContext);

  const data = {
    ScrapTicketNo: null,
    RequestBy: user?.employeeName,
    DivisionId: user?.divisionId,
    DepartmentId: user?.departmentId,
    DivisionName: user?.employeeDivision,
    DepartmentName: user?.employeeDepartment,
    IsReUseMaterial: false,
    IsReadAttachedDoc: false,
  };

  // const [numRowsv2, setNumRowsv2] = useState(1);
  //   const [currentScrapDetailIdv2, setCurrentScrapDetailIdv2] = useState<
  //   number | null
  // >(null);

  // const handleAddRowv2 = () => {
  //   const rowsToAdd = numRowsv2 > 0 ? numRowsv2 : 1; // Ensure at least one row is added
  //   const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
  //     Id: uuidv4(),
  //     Description: "",
  //     MaterialCode: "",
  //     Quantity: "",
  //     UOM: [{ Id: 1, title: "First" }],
  //     SAP_Area: [{ Id: 1, title: "First" }],
  //     GL_Code: "",
  //     Memo: "",
  //     isNew: true,
  //     Category: [{ Id: 1, title: "First" }], // Default category for new row
  //     //SerialNumbers: Array(5).fill({ Name: "" }), // Initialize with 5 blank fields
  //   }));
  //   setScrapDetailsv2([...scrapDetailv2, ...newRows]);
  //   console.log(scrapDetailv2);
  // };

  // const handleDeleteRowv2 = (id: number) => {
  //   setScrapDetailsv2(scrapDetailv2.filter((row: any) => row.Id !== id));
  // };

  // const handleInputChangev2 = (value: any, field: string, id: number) => {
  //   setScrapDetailsv2(
  //     scrapDetailv2.map((row: any) =>
  //       row.Id === id ? { ...row, [field]: value } : row
  //     )
  //   );
  // };

  const [numRows, setNumRows] = useState(1); // To hold the number of rows user wants to add
  // const [isModalVisible, setIsModalVisible] = useState(false); // Modal visibility state
  // const [currentScrapDetailId, setCurrentScrapDetailId] = useState<
  //   number | null
  // >(null); // Current ScrapDetail ID to manage serial numbers
  // const [serialNumbers, setSerialNumbers] = useState<string[]>(
  //   Array(5).fill("")
  // ); // Default 5 blank serial numbers

  const availableSubCategories = masters?.SubCategoryMasterSelView || [];
  const [selectedCategory, setSelectedCategory] = useState<number | null>(null);
  const [filteredSubCategories, setFilteredSubCategories] = useState<any[]>([]);

  const handleCategoryChange = (value: number) => {
    setSelectedCategory(value); // Update selected category
    form.setFieldsValue({ SubCategoryId: null }); // Reset SubCategory selection
  };

  // Filter subcategories based on selected category
  // const filteredSubCategories = masters?.SubCategoryMasterSelView.filter(
  //   (sub) => sub.CategoryId === selectedCategory
  // );

  // Filter subcategories based on selected category
  React.useEffect(() => {
    if (selectedCategory) {
      const filtered = availableSubCategories.filter(
        (sub) => sub.CategoryId === selectedCategory
      );
      setFilteredSubCategories(filtered); // Set filtered subcategories
    } else {
      setFilteredSubCategories([]); // Clear if no category selected
    }
  }, [selectedCategory]);

  React.useEffect(() => {
    if (categoryEvent > 0) {
      setSelectedCategory(categoryEvent);
      const filtered = availableSubCategories.filter(
        (sub) => sub.CategoryId === categoryEvent
      );
      setFilteredSubCategories(filtered);
    } else {
      setFilteredSubCategories([]);
    }
  }, [categoryEvent]);

  const handlePlantCodeChange = (value: number) => {
    const selectedPlant = masters?.PlantCodeMasterSelView.find(
      (item) => item.PlantCodeId === value
    );
    form.setFieldsValue({
      PlantNameId: selectedPlant?.PlantCodeId || null, // Set corresponding PlantName
    });
  };

  const handlePlantNameChange = (value: number) => {
    const selectedPlant = masters?.PlantCodeMasterSelView.find(
      (item) => item.PlantCodeId === value
    );
    form.setFieldsValue({
      PlantCodeId: selectedPlant?.PlantCodeId || null, // Set corresponding PlantCode
    });
  };

  const handleAddRow = () => {
    const rowsToAdd = numRows > 0 ? numRows : 1; // Ensure at least one row is added
    const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
      ScrapDetailsId: uuidv4(),
      ScrapId: 0,
      Description: null,
      MaterialCode: null,
      Quantity: null,
      UOMId: null,
      SAPAreaId: null,
      GlCode: null,
      Memo: null,
      IsNew: true,
      // Category: [{ Id: 1, title: "First" }], // Default category for new row
      // SerialNumbers: Array(5).fill({ Name: "" }), // Initialize with 5 blank fields
    }));
    setScrapDetails([...scrapDetails, ...newRows]);
    console.log(scrapDetails);
  };

  const handleDelete = (id: string): void => {
    deleteScrapDetails(id)
      .then((res) => {
        let rData = res.Data;
        if (rData === true) {
          void displayjsx.showSuccess(`Scrap Details removed successfully.`);
          setScrapDetails(
            scrapDetails.filter((row: any) => row.ScrapDetailsId != id)
          );
        }
      })
      .catch((error) => {
        void displayjsx.showErrorMsg(`Failed to delete.`);
      });
  };

  const showDeleteConfirm = (id: string): void => {
    Modal.confirm({
      title: "Are you sure you want to delete this scrap detail?",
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

  const handleDeleteRow = (id: number, ScrapId: number, IsNew: boolean) => {
    if (!IsNew && ScrapId > 0) {
      showDeleteConfirm(id.toString());
    } else {
      setScrapDetails(
        scrapDetails.filter((row: any) => row.ScrapDetailsId !== id)
      );
    }
  };

  const handleInputChange = (value: any, field: string, id: number) => {
    setScrapDetails(
      scrapDetails.map((row: any) =>
        row.ScrapDetailsId === id ? { ...row, [field]: value } : row
      )
    );
  };

  // const handleModalOpen = (scrapDetailId: number) => {
  //   setCurrentScrapDetailId(scrapDetailId);
  //   const scrapDetail = scrapDetails.find(
  //     (row: any) => row.Id === scrapDetailId
  //   );
  //   if (scrapDetail) {
  //     const serials = scrapDetail.SerialNumbers.map((sn: any) => sn.Name);
  //     //setSerialNumbers(scrapDetail.SerialNumbers.map((sn: any) => sn.Name));
  //     setSerialNumbers([...serials, ...Array(5 - serials.length).fill("")]);
  //   }
  //   setIsModalVisible(true);
  // };

  // const handleModalClose = () => {
  //   setIsModalVisible(false);
  // };

  // const handleSaveSerialNumbers = () => {
  //   console.log(scrapDetails);
  //   if (currentScrapDetailId !== null) {
  //     const updatedScrapDetails = scrapDetails.map((row: any) => {
  //       if (row.Id === currentScrapDetailId) {
  //         const updatedSerialNumbers = serialNumbers.map((name, index) => ({
  //           Id: row.SerialNumbers[index]?.Id || uuidv4(),
  //           ScrapDetailsId: currentScrapDetailId,
  //           Name: name,
  //         }));
  //         return { ...row, SerialNumbers: updatedSerialNumbers };
  //       }
  //       return row;
  //     });
  //     setScrapDetails(updatedScrapDetails);
  //     console.log(scrapDetails);
  //     setIsModalVisible(false);
  //   }
  // };

  // const handleSerialNumberChange = (index: number, value: string) => {
  //   const updatedSerialNumbers = [...serialNumbers];
  //   updatedSerialNumbers[index] = value;
  //   setSerialNumbers(updatedSerialNumbers);
  // };

  // const handleSubmit = (values: any) => {
  //   form.validateFields().then((values: any) => {
  //     const newRecords = scrapDetails.filter((row: any) => row.isNew);
  //     const existingRecords = scrapDetails.filter((row: any) => !row.isNew);

  //     console.log("Form Submitted with Values:", {
  //       ...values,
  //       newRecords,
  //       existingRecords,
  //     });
  //   });
  // };

  // Table columns for Scrap Details
  const columns = [
    {
      title: "Description",
      dataIndex: "Description",
      render: (Description: string, record: any) => (
        <Input
          value={Description}
          onChange={(e) =>
            handleInputChange(
              e.target.value,
              "Description",
              record.ScrapDetailsId
            )
          }
          disabled={isViewMode}
        />
      ),
    },
    {
      title: "Material Code",
      dataIndex: "MaterialCode",
      render: (MaterialCode: string, record: any) => (
        <Input
          value={MaterialCode}
          onChange={(e) =>
            handleInputChange(
              e.target.value,
              "MaterialCode",
              record.ScrapDetailsId
            )
          }
          disabled={isViewMode}
        />
      ),
    },
    {
      title: "Quantity",
      dataIndex: "Quantity",
      render: (Quantity: any, record: any) => (
        <InputNumber
          precision={2}
          placeholder="Enter Quantity"
          disabled={isViewMode}
          controls={false} // Hide the up/down buttons
          value={Quantity}
          onBlur={(e) => {
            const value = Number(e.target.value); // Convert to number
            if (value < 0 || isNaN(value)) {
              // Set null if value is less than 0 or invalid
              handleInputChange(null, "Quantity", record.ScrapDetailsId);
            }
          }}
          onChange={(value) =>
            handleInputChange(value, "Quantity", record.ScrapDetailsId)
          }
        />
      ),
    },
    {
      title: "UOM",
      width: 150,
      dataIndex: "UOMId",
      render: (UOMId: any, record: any) => (
        <Select
          placeholder="Select UOM"
          style={{ width: "95%" }}
          value={UOMId}
          onChange={(value) =>
            handleInputChange(value, "UOMId", record.ScrapDetailsId)
          }
          disabled={isViewMode}
        >
          {masters?.UOMMasterSelView.map((item) => (
            <Option key={item.UOMId} value={item.UOMId}>
              {item.UOMName}
            </Option>
          ))}
        </Select>
      ),
    },
    {
      title: "SAP Area",
      width: 150,
      dataIndex: "SAPAreaId",
      render: (SAPAreaId: any, record: any) => (
        <Select
          placeholder="Select SAP Area"
          style={{ width: "95%" }}
          value={SAPAreaId}
          onChange={(value) =>
            handleInputChange(value, "SAPAreaId", record.ScrapDetailsId)
          }
          disabled={isViewMode}
        >
          {masters?.SAPMasterSelView.map((item) => (
            <Option key={item.SAPId} value={item.SAPId}>
              {item.SAPName}
            </Option>
          ))}
        </Select>
      ),
    },

    // {
    //   title: "Category",
    //   dataIndex: "Category",
    //   render: (category: any, record: any) => (
    //     <Select
    //       value={category[0].Id}
    //       onChange={(value) =>
    //         handleInputChange(
    //           [{ Id: value, title: "Selected" }],
    //           "Category",
    //           record.Id
    //         )
    //       }
    //     >
    //       {data.Category.map((item) => (
    //         <Option key={item.Id} value={item.Id}>
    //           {item.title}
    //         </Option>
    //       ))}
    //     </Select>
    //   ),
    // },
    {
      title: "GL Code",
      dataIndex: "GlCode",
      render: (GlCode: any, record: any) => (
        <Input
          value={GlCode}
          onChange={(e) =>
            handleInputChange(e.target.value, "GlCode", record.ScrapDetailsId)
          }
          disabled={isViewMode}
        />
      ),
    },
    {
      title: "Memo",
      dataIndex: "Memo",
      render: (Memo: any, record: any) => (
        <Input
          value={Memo}
          onChange={(e) =>
            handleInputChange(e.target.value, "Memo", record.ScrapDetailsId)
          }
          disabled={isViewMode}
        />
      ),
    },
    // {
    //   title: "Manage Serial Numbers",
    //   render: (text: string, record: any) => (
    //     <Button type="link" onClick={() => handleModalOpen(record.Id)}>
    //       Manage Serial Numbers
    //     </Button>
    //   ),
    // },
    {
      title: "Action",
      render: (text: any, record: any) => (
        // <Button onClick={() => handleDeleteRow(record.Id)}>Delete</Button>
        <Button
          title="Delete"
          className="action-btn"
          icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
          onClick={() =>
            handleDeleteRow(record.ScrapDetailsId, record.ScrapId, record.IsNew)
          }
          disabled={isViewMode}
        />
      ),
    },
  ];

  // const columnsv2 = [
  //   {
  //     title: "Description",
  //     dataIndex: "Description",
  //     render: (text: string, record: any) => (
  //       <Input
  //         value={text}
  //         onChange={(e) =>
  //           handleInputChangev2(e.target.value, "Description", record.Id)
  //         }
  //       />
  //     ),
  //   },
  //   {
  //     title: "Material Code",
  //     dataIndex: "MaterialCode",
  //     render: (text: string, record: any) => (
  //       <Input
  //         value={text}
  //         onChange={(e) =>
  //           handleInputChangev2(e.target.value, "MaterialCode", record.Id)
  //         }
  //       />
  //     ),
  //   },
  //   {
  //     title: "Quantity",
  //     dataIndex: "Quantity",
  //     render: (text: string, record: any) => (
  //       <Input
  //         value={text}
  //         onChange={(e) =>
  //           handleInputChangev2(e.target.value, "Quantity", record.Id)
  //         }
  //       />
  //     ),
  //   },
  //   {
  //     title: "UOM",
  //     dataIndex: "UOM",
  //     render: (UOM: any, record: any) => (
  //       <Select
  //         value={UOM[0].Id}
  //         onChange={(value) =>
  //           handleInputChangev2(
  //             [{ Id: value, title: "Selected" }],
  //             "UOM",
  //             record.Id
  //           )
  //         }
  //       >
  //         {data.Category.map((item) => (
  //           <Option key={item.Id} value={item.Id}>
  //             {item.title}
  //           </Option>
  //         ))}
  //       </Select>
  //     ),
  //   },
  //   {
  //     title: "SAP Area",
  //     dataIndex: "SAP_Area",
  //     render: (SAP_Area: any, record: any) => (
  //       <Select
  //         value={SAP_Area[0].Id}
  //         onChange={(value) =>
  //           handleInputChangev2(
  //             [{ Id: value, title: "Selected" }],
  //             "SAP_Area",
  //             record.Id
  //           )
  //         }
  //       >
  //         {data.Category.map((item) => (
  //           <Option key={item.Id} value={item.Id}>
  //             {item.title}
  //           </Option>
  //         ))}
  //       </Select>
  //     ),
  //   },
  //   // {
  //   //   title: "Category",
  //   //   dataIndex: "Category",
  //   //   render: (category: any, record: any) => (
  //   //     <Select
  //   //       value={category[0].Id}
  //   //       onChange={(value) =>
  //   //         handleInputChangev2(
  //   //           [{ Id: value, title: "Selected" }],
  //   //           "Category",
  //   //           record.Id
  //   //         )
  //   //       }
  //   //     >
  //   //       {data.Category.map((item) => (
  //   //         <Option key={item.Id} value={item.Id}>
  //   //           {item.title}
  //   //         </Option>
  //   //       ))}
  //   //     </Select>
  //   //   ),
  //   // },
  //   {
  //     title: "GL Code",
  //     dataIndex: "GL_Code",
  //     render: (text: string, record: any) => (
  //       <Input
  //         value={text}
  //         onChange={(e) =>
  //           handleInputChangev2(e.target.value, "GL_Code", record.Id)
  //         }
  //       />
  //     ),
  //   },
  //   {
  //     title: "Memo",
  //     dataIndex: "Memo",
  //     render: (text: string, record: any) => (
  //       <Input
  //         value={text}
  //         onChange={(e) =>
  //           handleInputChangev2(e.target.value, "Memo", record.Id)
  //         }
  //       />
  //     ),
  //   },
  //   // {
  //   //   title: "Manage Serial Numbers",
  //   //   render: (text: string, record: any) => (
  //   //     <Button type="link" onClick={() => handleModalOpen(record.Id)}>
  //   //       Manage Serial Numbers
  //   //     </Button>
  //   //   ),
  //   // },
  //   {
  //     title: "Action",
  //     render: (text: string, record: any) => (
  //       // <Button onClick={() => handleDeleteRowv2(record.Id)}>Delete</Button>

  //       <Button
  //         title="Delete"
  //         className="action-btn"
  //         icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
  //         onClick={() => handleDeleteRowv2(record.Id)}
  //       />
  //     ),
  //   },
  // ];
  return (
    <>
      <Form
        form={form}
        layout="vertical"
        onFinish={onFinish}
        initialValues={data}
      >
        <Row gutter={16}>
          <Col span={6}>
            <Form.Item label="Scrap Ticket No" name="ScrapTicketNo">
              <Input
                style={{ width: "95%" }}
                placeholder="Scrap Ticket No"
                disabled={true}
              />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Requestor" name="RequestBy">
              <Input
                style={{ width: "95%" }}
                placeholder="Requestor"
                disabled={true}
              />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Division" name="DivisionName">
              <Input
                style={{ width: "95%" }}
                placeholder="Division"
                disabled={true}
              />
            </Form.Item>
            <Form.Item label="DivisionId" name="DivisionId" hidden>
              <Input disabled={true} />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Department" name="DepartmentName">
              <Input
                style={{ width: "95%" }}
                placeholder="Department"
                disabled={true}
              />
            </Form.Item>
            <Form.Item label="DepartmentId" name="DepartmentId" hidden>
              <Input disabled={true} />
            </Form.Item>
          </Col>
        </Row>

        <Row gutter={16}>
          <Col span={6}>
            <Form.Item
              label="Movement Type"
              name="MovementTypeId"
              rules={[{ required: true }]}
            >
              <Select
                style={{ width: "95%" }}
                placeholder="Select Movement Type"
                disabled={isViewMode}
              >
                {masters?.MovementTypeMasterSelView.map((item) => (
                  <Option key={item.MovementTypeId} value={item.MovementTypeId}>
                    {item.MovementTypeName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Category"
              name="CategoryId"
              rules={[{ required: true }]}
            >
              <Select
                style={{ width: "95%" }}
                onChange={handleCategoryChange}
                placeholder="Select Category"
                disabled={isViewMode}
              >
                {masters?.CategoryMasterSelView.map((item) => (
                  <Option key={item.CategoryId} value={item.CategoryId}>
                    {item.CategoryName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>

          <Col span={6}>
            <Form.Item
              label="Sub Category"
              name="SubCategoryId"
              rules={[{ required: true }]}
            >
              <Select
                placeholder="Select SubCategory"
                style={{ width: "95%" }}
                disabled={!selectedCategory || isViewMode}
              >
                {filteredSubCategories?.map((item) => (
                  <Option key={item.SubCategoryId} value={item.SubCategoryId}>
                    {item.SubCategoryName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Plan Code"
              name="PlantCodeId"
              rules={[{ required: true }]}
            >
              <Select
                onChange={handlePlantCodeChange}
                style={{ width: "95%" }}
                placeholder="Select Plant Code"
                disabled={isViewMode}
              >
                {masters?.PlantCodeMasterSelView.map((item) => (
                  <Option key={item.PlantCodeId} value={item.PlantCodeId}>
                    {item.PlantCode}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
        </Row>

        <Row gutter={16}>
          <Col span={6}>
            <Form.Item
              label="Plant Name"
              name="PlantNameId"
              rules={[{ required: true }]}
            >
              <Select
                onChange={handlePlantNameChange}
                style={{ width: "95%" }}
                placeholder="Select Plant Name"
                disabled={isViewMode}
              >
                {masters?.PlantCodeMasterSelView.map((item) => (
                  <Option key={item.PlantCodeId} value={item.PlantCodeId}>
                    {item.PlantCodeName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Production Line"
              name="ProductionLineId"
              rules={[{ required: true }]}
            >
              <Select
                style={{ width: "95%" }}
                placeholder="Select Production Line"
                disabled={isViewMode}
              >
                {masters?.ProductLineMasterSelView.map((item) => (
                  <Option key={item.ProductLineId} value={item.ProductLineId}>
                    {item.ProductLineName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Material Type"
              name="MaterialTypeId"
              rules={[{ required: true }]}
            >
              <Select
                style={{ width: "95%" }}
                placeholder="Select Material Type"
                disabled={isViewMode}
              >
                {masters?.MaterialTypeMasterSelView.map((item) => (
                  <Option key={item.MaterialTypeId} value={item.MaterialTypeId}>
                    {item.MaterialTypeName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="GL Code"
              name="GlCode"
              rules={[{ required: true }]}
            >
              <Input
                style={{ width: "95%" }}
                disabled={isViewMode}
                placeholder="Gl Code"
              />
            </Form.Item>
          </Col>
        </Row>

        <Row gutter={16}>
          <Col span={6}>
            <Form.Item
              label="Cost Center"
              name="CostCenter"
              rules={[{ required: true }]}
            >
              <Input
                style={{ width: "95%" }}
                disabled={isViewMode}
                placeholder="Cost Center"
              />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Comments"
              name="Comments"
              rules={[{ required: true, max: 1000 }]}
            >
              <Input.TextArea
                style={{ width: "95%" }}
                disabled={isViewMode}
                placeholder="Comments"
              />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="ReUse Material"
              name="IsReUseMaterial"
              valuePropName="checked"
            >
              <Switch disabled={isViewMode} />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Read Attached Document"
              name="IsReadAttachedDoc"
              valuePropName="checked"
            >
              <Switch disabled={isViewMode} />
            </Form.Item>
          </Col>
        </Row>

        <Row gutter={16}>
          <Col span={24}>
            <Form.Item label="Attachments" name="ScrapMasterAttachmentAdds">
              <Upload
                style={{ width: "95%" }}
                multiple
                beforeUpload={handleUpload}
                onRemove={handleRemove}
                maxCount={5}
                disabled={isViewMode}
                fileList={fileList}
                onPreview={(file) => {
                  if (file.status == "done") {
                    previewFile(
                      file,
                      DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
                      `${DOCUMENT_LIBRARIES.Scrap_Doc_Dir_PreFix + id}`,
                      DOCUMENT_LIBRARIES.Scrap_MasterAttchment
                    );
                  } else if (intialFolderName != "") {
                    previewFile(
                      file,
                      DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
                      `${intialFolderName}`,
                      DOCUMENT_LIBRARIES.Scrap_MasterAttchment
                    );
                  }
                }}
              >
                <Button icon={<UploadOutlined />} disabled={isViewMode}>
                  Upload Document
                </Button>
              </Upload>
            </Form.Item>
          </Col>
        </Row>

        {/* Scrap Details Section */}
        <Row gutter={16}>
          <Col span={24}>
            {/* Header Section */}
            <Row
              justify="space-between" // Distributes content with space between
              align="middle" // Aligns vertically in the center
              style={{ marginBottom: "16px" }}
            >
              {/* Header Title */}
              <Col>
                <h4 style={{ color: "red" }}>Scrap Details</h4>
              </Col>

              {/* Input and Button Section */}
              <Col style={{ display: "flex", gap: "8px" }}>
                <Input
                  type="number"
                  onChange={(e) => setNumRows(Number(e.target.value))}
                  placeholder="Number of Rows"
                  style={{ width: "200px" }} // Adjust width for consistent alignment
                  disabled={isViewMode}
                />
                <Button
                  type="primary"
                  onClick={handleAddRow}
                  disabled={isViewMode}
                >
                  Add Rows
                </Button>
              </Col>
            </Row>

            {/* Table Section */}
            <Table
              columns={columns}
              dataSource={scrapDetails}
              rowKey="Id"
              pagination={false}
              bordered
              size="small"
              style={{ marginBottom: 16 }}
            />
          </Col>
        </Row>

        {/* Re-Use Scrap Details Section */}
        <Row gutter={16}>
          {/* <Col span={24}> */}
          {/* Header Section */}
          {/* <Row
              justify="space-between" // Distributes content with space between
              align="middle" // Aligns vertically in the center
              style={{ marginBottom: "16px" }}
            > */}
          {/* Header Title */}
          {/* <Col>
                <h4 style={{ color: "red" }}>Re-Use Scrap Details</h4>
              </Col> */}

          {/* Input and Button Section */}
          {/* <Col style={{ display: "flex", gap: "8px" }}>
                <Input
                  type="number"
                  onChange={(e) => setNumRowsv2(Number(e.target.value))}
                  placeholder="Number of Rows"
                  style={{ width: "200px" }} // Adjust width for consistent alignment
                />
                <Button type="primary" onClick={handleAddRowv2}>
                  Add Rows
                </Button>
              </Col> */}
          {/* </Row> */}

          {/* Table Section */}
          {/* <Table
              columns={columnsv2}
              dataSource={scrapDetailv2}
              rowKey="Id"
              pagination={false}
              bordered
              size="small"
              style={{ marginBottom: 16 }}
            /> */}
          {/* </Col> */}
        </Row>

        {/* Modal for Managing Serial Numbers */}
        {/* <Modal
          title="Manage Serial Numbers"
          open={isModalVisible}
          //onOk={handleSaveSerialNumbers}
          onCancel={handleModalClose}
          okText="Save"
          cancelText="Cancel"
        >
          {serialNumbers.map((serialNumber, index) => (
            <Input
              key={index}
              value={serialNumber}
              onChange={(e) => handleSerialNumberChange(index, e.target.value)}
              placeholder={`Serial Number ${index + 1}`}
              style={{ marginBottom: 8 }}
            />
          ))}
        </Modal> */}
      </Form>
      <Spin spinning={mastersIsLoading} fullscreen />
    </>
  );
};

export default ScrapTicketForm;
