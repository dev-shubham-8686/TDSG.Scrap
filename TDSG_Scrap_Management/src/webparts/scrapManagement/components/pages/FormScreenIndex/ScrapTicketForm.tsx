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
  Modal,
} from "antd";
import { UploadOutlined } from "@ant-design/icons";
const { Option } = Select;
import { v4 as uuidv4 } from "uuid"; // For generating unique IDs
import { faTrash } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { UserContext } from "../../../context/userContext";

const ScrapTicketForm: React.FC<any> = ({
  form,
  scrapDetails,
  setScrapDetails,
  scrapDetailv2,
  setScrapDetailsv2,
}) => {

  const user = React.useContext(UserContext);
  console.log(user);

  const data = {
    ScrapTicketNo: "",
    Requestor: user?.employeeName,
    Division: user?.employeeDivision,
    Department: user?.employeeDepartment,
    MovementTypeId: "",
    CategoryId: "",
    SubCategoryId: "",
    PlantCodeId: "",
    PlantNameId: "",
    ProductionLineId: "",
    MaterialTypeId: "",
    GlCode: "",
    CostCenter: "",
    Comments: "",
    IsReUseMaterial: false,
    IsReadAttachedDoc: false,
    MovementType: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],
    Category: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],
    SubCategory: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],
    PlanCode: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],
    PlantName: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],
    ProductionLine: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],
    MaterialType: [
      { Id: 1, title: "First" },
      { Id: 2, title: "Second" },
      { Id: 3, title: "Third" },
    ],  
    Rm_ReUse: false,
    Read_Attached_Doc: false,
  };

  const [numRowsv2, setNumRowsv2] = useState(1);
  //   const [currentScrapDetailIdv2, setCurrentScrapDetailIdv2] = useState<
  //   number | null
  // >(null);

  const handleAddRowv2 = () => {
    const rowsToAdd = numRowsv2 > 0 ? numRowsv2 : 1; // Ensure at least one row is added
    const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
      Id: uuidv4(),
      Description: "",
      MaterialCode: "",
      Quantity: "",
      UOM: [{ Id: 1, title: "First" }],
      SAP_Area: [{ Id: 1, title: "First" }],
      GL_Code: "",
      Memo: "",
      isNew: true,
      Category: [{ Id: 1, title: "First" }], // Default category for new row
      //SerialNumbers: Array(5).fill({ Name: "" }), // Initialize with 5 blank fields
    }));
    setScrapDetailsv2([...scrapDetailv2, ...newRows]);
    console.log(scrapDetailv2);
  };

  const handleDeleteRowv2 = (id: number) => {
    setScrapDetailsv2(scrapDetailv2.filter((row: any) => row.Id !== id));
  };

  const handleInputChangev2 = (value: any, field: string, id: number) => {
    setScrapDetailsv2(
      scrapDetailv2.map((row: any) =>
        row.Id === id ? { ...row, [field]: value } : row
      )
    );
  };

  const [numRows, setNumRows] = useState(1); // To hold the number of rows user wants to add
  const [isModalVisible, setIsModalVisible] = useState(false); // Modal visibility state
  const [currentScrapDetailId, setCurrentScrapDetailId] = useState<
    number | null
  >(null); // Current ScrapDetail ID to manage serial numbers
  const [serialNumbers, setSerialNumbers] = useState<string[]>(
    Array(5).fill("")
  ); // Default 5 blank serial numbers

  const handleAddRow = () => {
    const rowsToAdd = numRows > 0 ? numRows : 1; // Ensure at least one row is added
    const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
      Id: uuidv4(),
      Description: "",
      MaterialCode: "",
      Quantity: "",
      UOM: [{ Id: 1, title: "First" }],
      SAP_Area: [{ Id: 1, title: "First" }],
      GL_Code: "",
      Memo: "",
      isNew: true,
      Category: [{ Id: 1, title: "First" }], // Default category for new row
      SerialNumbers: Array(5).fill({ Name: "" }), // Initialize with 5 blank fields
    }));
    setScrapDetails([...scrapDetails, ...newRows]);
    console.log(scrapDetails);
  };

  const handleDeleteRow = (id: number) => {
    setScrapDetails(scrapDetails.filter((row: any) => row.Id !== id));
  };

  const handleInputChange = (value: any, field: string, id: number) => {
    setScrapDetails(
      scrapDetails.map((row: any) =>
        row.Id === id ? { ...row, [field]: value } : row
      )
    );
  };

  const handleModalOpen = (scrapDetailId: number) => {
    setCurrentScrapDetailId(scrapDetailId);
    const scrapDetail = scrapDetails.find(
      (row: any) => row.Id === scrapDetailId
    );
    if (scrapDetail) {
      const serials = scrapDetail.SerialNumbers.map((sn: any) => sn.Name);
      //setSerialNumbers(scrapDetail.SerialNumbers.map((sn: any) => sn.Name));
      setSerialNumbers([...serials, ...Array(5 - serials.length).fill("")]);
    }
    setIsModalVisible(true);
  };

  const handleModalClose = () => {
    setIsModalVisible(false);
  };

  const handleSaveSerialNumbers = () => {
    console.log(scrapDetails);
    if (currentScrapDetailId !== null) {
      const updatedScrapDetails = scrapDetails.map((row: any) => {
        if (row.Id === currentScrapDetailId) {
          const updatedSerialNumbers = serialNumbers.map((name, index) => ({
            Id: row.SerialNumbers[index]?.Id || uuidv4(),
            ScrapDetailsId: currentScrapDetailId,
            Name: name,
          }));
          return { ...row, SerialNumbers: updatedSerialNumbers };
        }
        return row;
      });
      setScrapDetails(updatedScrapDetails);
      console.log(scrapDetails);
      setIsModalVisible(false);
    }
  };

  const handleSerialNumberChange = (index: number, value: string) => {
    const updatedSerialNumbers = [...serialNumbers];
    updatedSerialNumbers[index] = value;
    setSerialNumbers(updatedSerialNumbers);
  };

  const handleSubmit = (values: any) => {
    form.validateFields().then((values: any) => {
      const newRecords = scrapDetails.filter((row: any) => row.isNew);
      const existingRecords = scrapDetails.filter((row: any) => !row.isNew);

      console.log("Form Submitted with Values:", {
        ...values,
        newRecords,
        existingRecords,
      });
    });
  };

  // Table columns for Scrap Details
  const columns = [
    {
      title: "Description",
      dataIndex: "Description",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChange(e.target.value, "Description", record.Id)
          }
        />
      ),
    },
    {
      title: "Material Code",
      dataIndex: "MaterialCode",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChange(e.target.value, "MaterialCode", record.Id)
          }
        />
      ),
    },
    {
      title: "Quantity",
      dataIndex: "Quantity",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChange(e.target.value, "Quantity", record.Id)
          }
        />
      ),
    },
    {
      title: "UOM",
      dataIndex: "UOM",
      render: (UOM: any, record: any) => (
        <Select
          value={UOM[0].Id}
          onChange={(value) =>
            handleInputChange(
              [{ Id: value, title: "Selected" }],
              "UOM",
              record.Id
            )
          }
        >
          {data.Category.map((item) => (
            <Option key={item.Id} value={item.Id}>
              {item.title}
            </Option>
          ))}
        </Select>
      ),
    },
    {
      title: "SAP Area",
      dataIndex: "SAP_Area",
      render: (SAP_Area: any, record: any) => (
        <Select
          value={SAP_Area[0].Id}
          onChange={(value) =>
            handleInputChange(
              [{ Id: value, title: "Selected" }],
              "SAP_Area",
              record.Id
            )
          }
        >
          {data.Category.map((item) => (
            <Option key={item.Id} value={item.Id}>
              {item.title}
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
      dataIndex: "GL_Code",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChange(e.target.value, "GL_Code", record.Id)
          }
        />
      ),
    },
    {
      title: "Memo",
      dataIndex: "Memo",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) => handleInputChange(e.target.value, "Memo", record.Id)}
        />
      ),
    },
    {
      title: "Manage Serial Numbers",
      render: (text: string, record: any) => (
        <Button type="link" onClick={() => handleModalOpen(record.Id)}>
          Manage Serial Numbers
        </Button>
      ),
    },
    {
      title: "Action",
      render: (text: string, record: any) => (
        // <Button onClick={() => handleDeleteRow(record.Id)}>Delete</Button>
        <Button
          title="Delete"
          className="action-btn"
          icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
          onClick={() => handleDeleteRow(record.Id)}
        />
      ),
    },
  ];

  const columnsv2 = [
    {
      title: "Description",
      dataIndex: "Description",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChangev2(e.target.value, "Description", record.Id)
          }
        />
      ),
    },
    {
      title: "Material Code",
      dataIndex: "MaterialCode",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChangev2(e.target.value, "MaterialCode", record.Id)
          }
        />
      ),
    },
    {
      title: "Quantity",
      dataIndex: "Quantity",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChangev2(e.target.value, "Quantity", record.Id)
          }
        />
      ),
    },
    {
      title: "UOM",
      dataIndex: "UOM",
      render: (UOM: any, record: any) => (
        <Select
          value={UOM[0].Id}
          onChange={(value) =>
            handleInputChangev2(
              [{ Id: value, title: "Selected" }],
              "UOM",
              record.Id
            )
          }
        >
          {data.Category.map((item) => (
            <Option key={item.Id} value={item.Id}>
              {item.title}
            </Option>
          ))}
        </Select>
      ),
    },
    {
      title: "SAP Area",
      dataIndex: "SAP_Area",
      render: (SAP_Area: any, record: any) => (
        <Select
          value={SAP_Area[0].Id}
          onChange={(value) =>
            handleInputChangev2(
              [{ Id: value, title: "Selected" }],
              "SAP_Area",
              record.Id
            )
          }
        >
          {data.Category.map((item) => (
            <Option key={item.Id} value={item.Id}>
              {item.title}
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
    //         handleInputChangev2(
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
      dataIndex: "GL_Code",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChangev2(e.target.value, "GL_Code", record.Id)
          }
        />
      ),
    },
    {
      title: "Memo",
      dataIndex: "Memo",
      render: (text: string, record: any) => (
        <Input
          value={text}
          onChange={(e) =>
            handleInputChangev2(e.target.value, "Memo", record.Id)
          }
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
      render: (text: string, record: any) => (
        // <Button onClick={() => handleDeleteRowv2(record.Id)}>Delete</Button>

        <Button
          title="Delete"
          className="action-btn"
          icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
          onClick={() => handleDeleteRowv2(record.Id)}
        />
      ),
    },
  ];
  return (
    <Form
      form={form}
      layout="vertical"
      onFinish={handleSubmit}
      initialValues={data}
    >
      <Row gutter={16}>
        {/* <Col span={6}>
          <Form.Item label="Request Number" name="RequestNumber">
            <Input />
          </Form.Item>
        </Col> */}
        <Col span={6}>
          <Form.Item label="Scrap Ticket No" name="ScrapTicketNo">
            <Input />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Requestor" name="Requestor">
            <Input disabled />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Division" name="Division">
            <Input />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Department" name="Department">
            <Input />
          </Form.Item>
        </Col>
      </Row>

      <Row gutter={16}>
        <Col span={6}>
          <Form.Item label="Movement Type" name="MovementType">
            <Select>
              {data.MovementType.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Category" name="Category">
            <Select>
              {data.Category.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Sub Category" name="SubCategory">
            <Select>
              {data.SubCategory.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Plan Code" name="PlanCode">
            <Select>
              {data.PlanCode.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        {/* <Col span={6}>
          <Form.Item label="Plant Name" name="PlantName">
            <Select>
              {data.PlantName.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col> */}
      </Row>

      <Row gutter={16}>
        <Col span={6}>
          <Form.Item label="Plant Name" name="PlantName">
            <Select>
              {data.PlantName.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Production Line" name="ProductionLine">
            <Select>
              {data.ProductionLine.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Material Type" name="MaterialType">
            <Select>
              {data.MaterialType.map((item) => (
                <Option key={item.Id} value={item.Id}>
                  {item.title}
                </Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="GL Code" name="GlCode">
            <Input />
          </Form.Item>
        </Col>
        {/* <Col span={6}>
          <Form.Item label="Cost Center" name="CostCenter">
            <Input />
          </Form.Item>
        </Col> */}
      </Row>

      <Row gutter={16}>
        {/* <Col span={6}>
          <Form.Item label="Scrap Ticket No" name="ScrapTicketNo">
            <Input />
          </Form.Item>
        </Col> */}
        <Col span={6}>
          <Form.Item label="Cost Center" name="CostCenter">
            <Input />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Comments" name="Comments">
            <Input.TextArea />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item
            label="ReUse Material"
            name="Rm_ReUse"
            valuePropName="checked"
          >
            <Switch />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item
            label="Read Attached Document"
            name="Read_Attached_Doc"
            valuePropName="checked"
          >
            <Switch />
          </Form.Item>
        </Col>
      </Row>
      <Row gutter={16}>
        <Col span={24}>
          <Form.Item label="Attachments" name="Attachments">
            <Upload
              name="file"
              action="/upload" // This is the endpoint to handle the file upload
              listType="picture"
              multiple
              showUploadList={{ showRemoveIcon: true }}
            >
              <Button icon={<UploadOutlined />}>Upload Files</Button>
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
              />
              <Button type="primary" onClick={handleAddRow}>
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
        <Col span={24}>
          {/* Header Section */}
          <Row
            justify="space-between" // Distributes content with space between
            align="middle" // Aligns vertically in the center
            style={{ marginBottom: "16px" }}
          >
            {/* Header Title */}
            <Col>
              <h4 style={{ color: "red" }}>Re-Use Scrap Details</h4>
            </Col>

            {/* Input and Button Section */}
            <Col style={{ display: "flex", gap: "8px" }}>
              <Input
                type="number"
                onChange={(e) => setNumRowsv2(Number(e.target.value))}
                placeholder="Number of Rows"
                style={{ width: "200px" }} // Adjust width for consistent alignment
              />
              <Button type="primary" onClick={handleAddRowv2}>
                Add Rows
              </Button>
            </Col>
          </Row>

          {/* Table Section */}
          <Table
            columns={columnsv2}
            dataSource={scrapDetailv2}
            rowKey="Id"
            pagination={false}
            bordered
            size="small"
            style={{ marginBottom: 16 }}
          />
        </Col>
      </Row>

      {/* Modal for Managing Serial Numbers */}
      <Modal
        title="Manage Serial Numbers"
        open={isModalVisible}
        onOk={handleSaveSerialNumbers}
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
      </Modal>
    </Form>
  );
};

export default ScrapTicketForm;
