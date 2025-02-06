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
  faEye,
  faFileUpload,
  faPlusCircle,
  faTrash,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { UserContext } from "../../../context/userContext";
import useScrapMasterSelection from "../../../api/query/useGetScrapMasterSelection";
import {
  checkAndCreateFolder,
  previewFile,
  uploadFile,
} from "../../../api/fileUploadApi";
import { DOCUMENT_LIBRARIES } from "../../../GLOBAL_CONSTANT";
import { useDeleteScrapDetails } from "../../../api/command/deleteScrapDetails";
import displayjsx from "../../../utils/displayjsx";
import { useDeleteReUseScrapDetails } from "../../../api/command/deleteReUseScrapDetails";
//import { deleteScrapSerialAttchment } from "../../../api/command/deleteScrapSerialAttchment";
import DeleteFileModal from "../../common/deleteFileModal";
import { WebPartContext } from "../../../context/webpartContext";
//import { addScrapSerialAttchment } from "../../../api/command/addScrapSerialAttchment";
//import { getScrapMasterById } from "../../../api/query/getScrapMasterById";
import {
  DeleteSerialFileModel,
  // AppUploadFileModel,
  SerialNumMasterModel,
} from "./ScrapTicketMain";
import { getBase64 } from "../../../api/utility/utility";
import { useGetSerialNumByScrapDetailsId } from "../../../api/query/getSerialNumByScrapDetailsId";

interface IScrapTicketFormProps {
  form: any;
  scrapDetails: any;
  setScrapDetails: any;
  reUseScrapDetail: any;
  setReUseScrapDetail: any;
  isEditMode: any;
  isViewMode: any;
  onFinish: any;
  handleUpload: any;
  handleRemove: any;
  fileList: any;
  intialFolderName: any;
  id: any;
  categoryEvent: any;
  serialNumList: any;
  setSerialNumList: any;
  deletedSerialNumList: SerialNumMasterModel[];
  setDeletedSerialNumList: React.Dispatch<
    React.SetStateAction<SerialNumMasterModel[]>
  >;
  deletedSerialFileList: DeleteSerialFileModel[];
  setDeletedSerialFileList: React.Dispatch<
    React.SetStateAction<DeleteSerialFileModel[]>
  >;
}

const ScrapTicketForm: React.FC<IScrapTicketFormProps> = ({
  form,
  scrapDetails,
  setScrapDetails,
  reUseScrapDetail,
  setReUseScrapDetail,
  isEditMode,
  isViewMode,
  onFinish,
  handleUpload,
  handleRemove,
  fileList,
  intialFolderName,
  id,
  categoryEvent,
  serialNumList,
  setSerialNumList,
  deletedSerialNumList,
  setDeletedSerialNumList,
  deletedSerialFileList,
  setDeletedSerialFileList,
}) => {
  const { data: masters, isLoading: mastersIsLoading } =
    useScrapMasterSelection();

  const user = React.useContext(UserContext);
  const [loading, setLoading] = React.useState(false);
  const webPartContext = React.useContext(WebPartContext);
  // const [deletedSerialNumList, setDeletedSerialNumList] = React.useState<
  //   SerialNumMasterModel[]
  // >([]);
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

  const [isModalVisible, setIsModalVisible] = React.useState(false);
  const [serialApiNumData, setSerialApiNumData] = React.useState<any[]>([]);

  const [isUploadModalVisible, setIsUploadModalVisible] = useState(false);
  const [selectedRecord, setSelectedRecord] = useState<any>(null);

  const handleUploadModalOpen = (record: any) => {
    setSelectedRecord(record);
    setIsUploadModalVisible(true);
  };

  const handleUploadModalClose = () => {
    setIsUploadModalVisible(false);
    setSelectedRecord(null);
  };

  const mutationOfuseGetSerialNumByScrapDetailsId =
    useGetSerialNumByScrapDetailsId();

  const handleView = async (record: any) => {
    try {
      setLoading(true);
      const data = await mutationOfuseGetSerialNumByScrapDetailsId.mutateAsync(
        record.ScrapDetailsId
      );
      setSerialApiNumData(data.Data); // Set fetched data
      setIsModalVisible(true); // Show the modal
    } catch (error) {
      console.error("Error fetching serial numbers:", error);
    } finally {
      setLoading(false);
    }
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

  // To hold the number of rows user wants to add

  // const [isModalVisible, setIsModalVisible] = useState(false); // Modal visibility state
  // const [currentScrapDetailId, setCurrentScrapDetailId] = useState<
  //   number | null
  // >(null); // Current ScrapDetail ID to manage serial numbers
  // const [serialNumbers, setSerialNumbers] = useState<string[]>(
  //   Array(5).fill("")
  // ); // Default 5 blank serial numbers

  //#region Form Category And Handle Changes

  const availableSubCategories = masters?.SubCategoryMasterSelView || [];
  const [selectedCategory, setSelectedCategory] = useState<number | null>(null);
  const [filteredSubCategories, setFilteredSubCategories] = useState<any[]>([]);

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

  const handleCategoryChange = (value: number) => {
    setSelectedCategory(value); // Update selected category
    form.setFieldsValue({ SubCategoryId: null }); // Reset SubCategory selection
  };

  //#endregion

  //#region ScrapDetails Handlers

  const [numRows, setNumRows] = useState(1);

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
      ScrapMasterDetailsAttachmentView: [],
      IsFileUpload: null,
      IsSerialAdd: null,
      // Category: [{ Id: 1, title: "First" }], // Default category for new row
      // SerialNumbers: Array(5).fill({ Name: "" }), // Initialize with 5 blank fields
    }));
    setScrapDetails([...scrapDetails, ...newRows]);
    console.log(scrapDetails);
  };

  const useDeleteScrapDetailsMutation = useDeleteScrapDetails()

  const handleDelete = (id: string): void => {
    setLoading(true);
    useDeleteScrapDetailsMutation.mutateAsync(id)
      .then((res) => {
        setLoading(false);
        let rData = res.Data;
        if (rData === true) {
          void displayjsx.showSuccess(`Scrap Details removed successfully.`);
          setScrapDetails(
            scrapDetails.filter((row: any) => row.ScrapDetailsId != id)
          );
        }
      })
      .catch((error) => {
        setLoading(false);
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

  const mapSerialNumFilesAttachments = (attachments: any): any[] => {
    debugger;
    return attachments.map((fileObj: any) => {
      return {
        uid: fileObj.ScrapDetailsAttachmentId, // Unique ID of the file
        name: fileObj.DocumentName, // File name
        status: !fileObj.IsNew ? "done" : null, // Status of the upload (done, uploading, etc.)
        url: null, // You can set this if you have a URL for the file
      } as any;
    });
  };

  const handleInputChange = (value: any, field: string, id: number) => {
    setScrapDetails(
      scrapDetails.map((row: any) =>
        row.ScrapDetailsId === id ? { ...row, [field]: value } : row
      )
    );
  };

  const handleSerialNumFileRemove2 = async (file: any, record: any) => {
    const confirm = await DeleteFileModal(file.name);
    if (confirm) {
      if (file.status === "done") {
        setDeletedSerialFileList((x) => [...x, file.uid]);
      }

      setScrapDetails(
        scrapDetails.map((row: any) =>
          row.ScrapDetailsId === record.ScrapDetailsId
            ? {
                ...row,
                ScrapMasterDetailsAttachmentView:
                  row.ScrapMasterDetailsAttachmentView.filter(
                    (attachment: any) =>
                      attachment.ScrapDetailsAttachmentId !== file.uid
                  ),
              }
            : row
        )
      );

      void displayjsx.showSuccess(`${file.name} removed successfully.`);
      setIsUploadModalVisible(false);
      //message.success(`${file.name} removed successfully.`);
      //setSerialNumFileList(newFileList);
    }
  };

  // Handle file upload
  const handleSerialNumFileUpload2 = async (file: any, record: any) => {
    debugger;
    const uniqueFileName = `${file.name.split(".")[0]}_${Date.now()}.${file.name
      .split(".")
      .pop()}`;

    debugger;
    const serialFileList = record.ScrapMasterDetailsAttachmentView || [];

    const MAX_FILES = 1;
    const MAX_FILE_SIZE_MB = 10;
    const ALLOWED_FILE_TYPES = [
      //"application/msword",
      //"application/vnd.openxmlformats-officedocument.wordprocessingml.document",
      "application/vnd.ms-excel",
      "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
      //"application/pdf",
      //"application/vnd.ms-powerpoint",
      //"application/vnd.openxmlformats-officedocument.presentationml.presentation",
      //"image/jpeg", // Added for JPG and JPEG
      //"image/png", // Added for PNG
    ];

    // Check if the file with the same name already exists in the fileList
    const isDuplicate = serialFileList.some(
      (existingFile: any) => existingFile.name === uniqueFileName
    );

    if (isDuplicate) {
      // Display a message indicating that the file already exists
      void displayjsx.showErrorMsg(
        `File with the name "${uniqueFileName}" already exists.`
      );
      return false; // Prevent the file from being added to the list
    }

    // Validate the maximum file count
    if (serialFileList.length >= MAX_FILES) {
      void displayjsx.showErrorMsg(
        `Cannot upload more than ${MAX_FILES} files.`
      );
      return false;
    }

    // Validate file size (convert size from bytes to MB)
    const fileSizeInMB = file.size / (1024 * 1024);
    if (fileSizeInMB > MAX_FILE_SIZE_MB) {
      void displayjsx.showErrorMsg(
        `File "${uniqueFileName}" exceeds the size limit of ${MAX_FILE_SIZE_MB} MB.`
      );
      return false;
    }

    // Validate file type using `some` instead of `includes`
    const isAllowedFileType = ALLOWED_FILE_TYPES.some(
      (type) => type === file.type
    );

    if (!isAllowedFileType) {
      void displayjsx.showErrorMsg(
        `File type not supported. Allowed types are: Excel.`
      );
      return false;
    }

    if (
      isEditMode
      //&& !record.IsNew
    ) {
      const folderName = DOCUMENT_LIBRARIES.Scrap_Doc_Dir_PreFix + id;
      const uploadFileItem = file; // Process only the new file

      if (uploadFileItem && folderName) {
        try {
          setLoading(true);

          // Check and create folder if necessary
          const isValidFolder = await checkAndCreateFolder(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );

          console.log(isValidFolder);
          // Upload the file
          await uploadFile(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            uploadFileItem,
            uniqueFileName,
            //uploadFileItem.name,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );

          // Add a record in the technical attachments
          // await addScrapSerialAttchment(user?.employeeId.toString() ?? "", {
          //   ScrapDetailsId: record.ScrapDetailsId,
          //   DocumentName: uniqueFileName,
          //   FileBaseString: await getBase64(file),
          //   //CreatedBy: user?.employeeId,
          // });

          // Refresh the technical instruction to get the updated file list
          // const data = await getScrapMasterById(id!);
          // const returnValue = data.Data.ScrapMasterDetailsView;
          // debugger;
          // const getScrapDetails = returnValue.find(
          //   (x: any) => x.ScrapDetailsId == record.ScrapDetailsId
          // );
          // const getFileList = getScrapDetails.ScrapMasterDetailsAttachmentView;
          // debugger;

          let uploadNewFile = {
            ScrapDetailsAttachmentId: file.uid,
            ScrapDetailsId: record.ScrapDetailsId,
            DocumentName: uniqueFileName,
            DocumentFilePath: null,
            FileBaseString: await getBase64(file),
            IsNew: true,
            //url: null,
          };

          let newFiles = [
            ...record.ScrapMasterDetailsAttachmentView,
            uploadNewFile,
          ];

          handleInputChange(
            newFiles,
            "ScrapMasterDetailsAttachmentView",
            record.ScrapDetailsId
          );

          // setScrapDetails(
          //   scrapDetails.map((row: any) =>
          //     row.ScrapDetailsId === record.ScrapDetailsId
          //       ? {
          //           ...row,
          //           ScrapMasterDetailsAttachmentView:
          //           mapSerialNumFilesAttachments(getFileList)
          //         }
          //       : row
          //   )
          // );

          // setSerialNumFileList(
          //   mapSerialNumFilesAttachments(returnValue.ScrapMasterAttachmentView)
          // );
          void displayjsx.showSuccess(
            `${uploadFileItem.name} saved successfully.`
          );
        } catch (error) {
          setLoading(false);
          void displayjsx.showErrorMsg(
            `Failed to saved ${uploadFileItem.name}.`
          );
          //console.error("Error uploading files:", error);
        } finally {
          setLoading(false);
          setIsUploadModalVisible(false);
        }
      }
    } else {
      if (intialFolderName == "") {
        // setIntialFolderName(
        //   `${user?.employeeId}_${Date.now().toString().slice(-6)}`
        // );
      } else {
      }

      const folderName = intialFolderName;

      const uploadFileItem = file; // Process only the new file
      if (uploadFileItem) {
        try {
          setLoading(true);
          // Check and create folder if necessary
          const isValidFolder = await checkAndCreateFolder(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );

          console.log(isValidFolder);
          // Upload the file
          await uploadFile(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            uploadFileItem,
            uniqueFileName,
            //uploadFileItem.name,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );
          // If no duplicate, add the file to the fileList directly
          //setSerialNumFileList([...serialNumFileList, file]);
          debugger;

          let uploadNewFile = {
            ScrapDetailsAttachmentId: file.uid,
            ScrapDetailsId: record.ScrapDetailsId,
            DocumentName: uniqueFileName,
            DocumentFilePath: null,
            FileBaseString: await getBase64(file),
            IsNew: true,
          };

          let newFiles = [
            ...record.ScrapMasterDetailsAttachmentView,
            uploadNewFile,
          ];

          handleInputChange(
            newFiles,
            "ScrapMasterDetailsAttachmentView",
            record.ScrapDetailsId
          );

          // setScrapDetails(
          //   scrapDetails.map((row: any) =>
          //     row.ScrapDetailsId === record.ScrapDetailsId
          //       ? {
          //           ...row,
          //           ScrapMasterDetailsAttachmentView: [
          //             ...(row.ScrapMasterDetailsAttachmentView || []), // Preserve existing files
          //             ...file, // Add new files
          //           ],

          //         }
          //       : row
          //   )
          // );
        } catch (error) {
          setLoading(false);
          void displayjsx.showErrorMsg(
            `Failed to saved ${uploadFileItem.name}.`
          );
        } finally {
          setLoading(false);
          setIsUploadModalVisible(false);
        }
      }
    }

    // Return false to prevent the default upload behavior
    return false;
  };

  //#endregion

  //#region ReUseScrap Handlers

  const [numReuseScrapRows, setNumReuseScrapRows] = useState(1);

  const handleAddReUseScrapRow = () => {
    const rowsToAdd = numReuseScrapRows > 0 ? numReuseScrapRows : 1; // Ensure at least one row is added
    const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
      ReUseScrapDetailsId: uuidv4(),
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
    setReUseScrapDetail([...reUseScrapDetail, ...newRows]);
    console.log(reUseScrapDetail);
  };

  const useDeleteReUseScrapDetailsMutation = useDeleteReUseScrapDetails();

  const handleReUseScrapDelete = (id: string): void => {
    setLoading(true);
    useDeleteReUseScrapDetailsMutation.mutateAsync(id)
      .then((res) => {
        setLoading(false);
        let rData = res.Data;
        if (rData === true) {
          void displayjsx.showSuccess(
            `ReUseScrap Details removed successfully.`
          );
          setReUseScrapDetail(
            reUseScrapDetail.filter((row: any) => row.ReUseScrapDetailsId != id)
          );
        }
      })
      .catch((error) => {
        setLoading(false);
        void displayjsx.showErrorMsg(`Failed to delete.`);
      });
  };

  const showReUseScrapDeleteConfirm = (id: string): void => {
    Modal.confirm({
      title: "Are you sure you want to delete this reuse scrap detail?",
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
      onOk: () => handleReUseScrapDelete(id),
    });
  };

  const handleReUseScrapDeleteRow = (
    id: number,
    ReUseScrapDetailsId: number,
    IsNew: boolean
  ) => {
    if (!IsNew && ReUseScrapDetailsId > 0) {
      showReUseScrapDeleteConfirm(id.toString());
    } else {
      setReUseScrapDetail(
        reUseScrapDetail.filter((row: any) => row.ReUseScrapDetailsId !== id)
      );
    }
  };

  const handleReUseScrapInputChange = (
    value: any,
    field: string,
    id: number
  ) => {
    setReUseScrapDetail(
      reUseScrapDetail.map((row: any) =>
        row.ReUseScrapDetailsId === id ? { ...row, [field]: value } : row
      )
    );
  };

  //#endregion

  //#region SerialNumbers CMT block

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

  //#endregion

  //#region SerailNum Handlers

  interface ScrapDetailsCurrentSelectionModel {
    ScrapDetailsId: string;
    Quantity: string;
  }

  const [isSerialModalVisible, setIsSerialModalVisible] = useState(false);
  const [scrapDetailsCurrentSelection, setScrapDetailsCurrentSelection] =
    useState<ScrapDetailsCurrentSelectionModel | null>(null);

  // const handleAddSerialNum = () => {
  //   const newSerialNum: SerialNumMasterModel = {
  //     SerialNumId: `SN-${Date.now()}`, // Unique ID
  //     ScrapDetailsId: null,
  //     SerialNumText: null,
  //   };
  //   setSerialNumList((prevList: any) => [...prevList, newSerialNum]);
  // };

  const handleSerialModelOpen = (record: any) => {
    setScrapDetailsCurrentSelection({
      Quantity: record.Quantity,
      ScrapDetailsId: record.ScrapDetailsId,
    });

    // Get existing serial numbers for the selected ScrapDetailsId
    const getExistingSerialNums = serialNumList.filter(
      (x: any) => x.ScrapDetailsId === record.ScrapDetailsId
    );

    if (!getExistingSerialNums || getExistingSerialNums.length === 0) {
      // No existing serial numbers, create new ones
      const newSerialNumList = Array.from(
        { length: record.Quantity },
        (_, index) => ({
          SerialNumId: uuidv4(), // Unique ID for each serial number
          ScrapDetailsId: record.ScrapDetailsId,
          SerialNumText: null,
          IsNew: true,
        })
      );
      setSerialNumList([...serialNumList, ...newSerialNumList]);
    } else if (getExistingSerialNums.length === record.Quantity) {
      // Exact match, do nothing
    } else if (getExistingSerialNums.length > record.Quantity) {
      // Too many serial numbers, remove excess inputs
      // const updatedList = serialNumList.filter(
      //   (x: any) =>
      //     x.ScrapDetailsId !== record.ScrapDetailsId || // Keep other ScrapDetailsIds
      //     getExistingSerialNums.indexOf(x) < record.Quantity // Keep only the required amount
      // );
      // setSerialNumList(updatedList);
    } else if (getExistingSerialNums.length < record.Quantity) {
      // Not enough serial numbers, add missing inputs
      const additionalSerialNums = Array.from(
        { length: record.Quantity - getExistingSerialNums.length },
        (_, index) => ({
          SerialNumId: uuidv4(), // Unique ID for each serial number
          ScrapDetailsId: record.ScrapDetailsId,
          SerialNumText: null,
          IsNew: true,
        })
      );
      setSerialNumList([...serialNumList, ...additionalSerialNums]);
    }
    setIsSerialModalVisible(true);
  };

  const handleSerialNumChange = (id: string, value: string | null) => {
    setSerialNumList((prevList: any) =>
      prevList.map((item: any) =>
        item.SerialNumId === id ? { ...item, SerialNumText: value } : item
      )
    );
  };

  const handleSave = () => {
    console.log("Saved Serial Numbers:", serialNumList);
    setIsSerialModalVisible(false);
  };

  const handleRemoveSerialNum = (serialNumId: string) => {
    setSerialNumList((prevList: any) => {
      const serialNumToRemove = prevList.find(
        (serialNum: any) => serialNum.SerialNumId == serialNumId
      );
      if (serialNumToRemove) {
        // Add the removed serial number to the deleted list
        // if (!serialNumToRemove.IsNew) {
        setDeletedSerialNumList((prevDeletedList) => [
          ...prevDeletedList,
          serialNumToRemove,
        ]);
        // }
      }
      // Return the updated list without the removed serial number
      return prevList.filter(
        (serialNum: any) => serialNum.SerialNumId != serialNumId
      );
    });
    console.log(deletedSerialNumList);
  };

  //#endregion

  //#region Table columns for Scrap Details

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
    {
      title: "Serial Numbers",
      render: (text: string, record: any) => (
        <>
          <div style={{ display: "flex", alignItems: "center", gap: "8px" }}>
            {!record.IsSerialAdd ? (
              <Button
                title="Upload"
                className="action-btn"
                icon={<FontAwesomeIcon title="Upload" icon={faFileUpload} />}
                onClick={() => handleUploadModalOpen(record)}
                disabled={isViewMode}
              />
            ) : null}

            {(record.ScrapMasterDetailsAttachmentView != null &&
              record.ScrapMasterDetailsAttachmentView.length > 0) ||
            record.IsFileUpload ? null : (
              <Button
                title="Add"
                className="action-btn"
                icon={<FontAwesomeIcon title="Add" icon={faPlusCircle} />}
                onClick={() => handleSerialModelOpen(record)}
                disabled={isViewMode}
              />
            )}

            {!record.IsNew && (
              <Button
                title="View"
                className="action-btn"
                icon={<FontAwesomeIcon title="View" icon={faEye} />}
                onClick={() => handleView(record)}
              />
            )}
          </div>
        </>
      ),
    },
    {
      title: "Action",
      render: (text: any, record: any) => (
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
  //#endregion

  //#region  Table columns for  ReScrap Details
  const reuse_scrap_section_columns = [
    {
      title: "Description",
      dataIndex: "Description",
      render: (Description: string, record: any) => (
        <Input
          value={Description}
          onChange={(e) =>
            handleReUseScrapInputChange(
              e.target.value,
              "Description",
              record.ReUseScrapDetailsId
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
            handleReUseScrapInputChange(
              e.target.value,
              "MaterialCode",
              record.ReUseScrapDetailsId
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
              handleReUseScrapInputChange(
                null,
                "Quantity",
                record.ReUseScrapDetailsId
              );
            }
          }}
          onChange={(value) =>
            handleReUseScrapInputChange(
              value,
              "Quantity",
              record.ReUseScrapDetailsId
            )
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
            handleReUseScrapInputChange(
              value,
              "UOMId",
              record.ReUseScrapDetailsId
            )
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
            handleReUseScrapInputChange(
              value,
              "SAPAreaId",
              record.ReUseScrapDetailsId
            )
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
    {
      title: "GL Code",
      dataIndex: "GlCode",
      render: (GlCode: any, record: any) => (
        <Input
          value={GlCode}
          onChange={(e) =>
            handleReUseScrapInputChange(
              e.target.value,
              "GlCode",
              record.ReUseScrapDetailsId
            )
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
            handleReUseScrapInputChange(
              e.target.value,
              "Memo",
              record.ReUseScrapDetailsId
            )
          }
          disabled={isViewMode}
        />
      ),
    },
    {
      title: "Action",
      render: (text: any, record: any) => (
        <Button
          title="Delete"
          className="action-btn"
          icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
          onClick={() =>
            handleReUseScrapDeleteRow(
              record.ReUseScrapDetailsId,
              record.ScrapId,
              record.IsNew
            )
          }
          disabled={isViewMode}
        />
      ),
    },
  ];
  //#endregion

  console.log(selectedRecord);
  return (
    <>
      <Form
        form={form}
        layout="vertical"
        onFinish={onFinish}
        initialValues={data}
      >
        <Form.Item
          label="DeletedSerialNumList"
          name="DeletedSerialNumList"
          hidden
        >
          <Input disabled={true} />
        </Form.Item>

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
              rowKey="ScrapDetailsId"
              pagination={false}
              bordered
              size="small"
              scroll={{ x: "max-content" }}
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
                <h4 style={{ color: "red" }}>ReUseScrap Details</h4>
              </Col>

              {/* Input and Button Section */}
              <Col style={{ display: "flex", gap: "8px" }}>
                <Input
                  type="number"
                  onChange={(e) => setNumReuseScrapRows(Number(e.target.value))}
                  placeholder="Number of Rows"
                  style={{ width: "200px" }} // Adjust width for consistent alignment
                  disabled={isViewMode}
                />
                <Button
                  type="primary"
                  onClick={handleAddReUseScrapRow}
                  disabled={isViewMode}
                >
                  Add Rows
                </Button>
              </Col>
            </Row>

            {/* Table Section */}
            <Table
              columns={reuse_scrap_section_columns}
              dataSource={reUseScrapDetail}
              rowKey="ReUseScrapDetailsId"
              pagination={false}
              bordered
              size="small"
              style={{ marginBottom: 16 }}
            />
          </Col>
        </Row>
        {/* Modal for Managing Serial Numbers */}
        <Modal
          title="Add Serial Numbers"
          open={isSerialModalVisible}
          onOk={handleSave}
          onCancel={() => setIsSerialModalVisible(false)}
          // footer={[
          //   <Button key="cancel" onClick={() => setIsSerialModalVisible(false)}>
          //     Cancel
          //   </Button>,
          //   <Button key="save" type="primary" onClick={handleSave}>
          //     Save
          //   </Button>,
          // ]}
        >
          <Form layout="vertical">
            {serialNumList
              .filter(
                (x: any) =>
                  x.ScrapDetailsId ===
                  scrapDetailsCurrentSelection?.ScrapDetailsId
              )
              .map((serialNum: any, index: any) => (
                <Form.Item
                  key={serialNum.SerialNumId}
                  style={{ marginBottom: "10px" }}
                >
                  <div style={{ display: "flex", alignItems: "center" }}>
                    <Input
                      type="text"
                      value={serialNum.SerialNumText ?? ""}
                      onChange={(e) =>
                        handleSerialNumChange(
                          serialNum.SerialNumId,
                          e.target.value
                        )
                      }
                      placeholder={`Serial Number ${index + 1}`}
                      style={{ flex: 1, marginRight: "10px" }}
                    />
                    <Button
                      className="action-btn"
                      icon={<FontAwesomeIcon title="Delete" icon={faTrash} />}
                      onClick={() =>
                        handleRemoveSerialNum(serialNum.SerialNumId)
                      }
                    />
                  </div>
                </Form.Item>
              ))}
          </Form>
        </Modal>

        {/* Upload Modal */}
        <Modal
          title="Upload File"
          open={isUploadModalVisible}
          onCancel={handleUploadModalClose}
          footer={[
            <Button key="cancel" onClick={handleUploadModalClose}>
              Cancel
            </Button>,
          ]}
        >
          {selectedRecord && (
            <Upload
              maxCount={1}
              fileList={
                // selectedRecord.IsNew
                //   ?
                //   selectedRecord.ScrapMasterDetailsAttachmentView
                //   :
                mapSerialNumFilesAttachments(
                  selectedRecord.ScrapMasterDetailsAttachmentView
                )
              }
              multiple
              beforeUpload={(file) =>
                handleSerialNumFileUpload2(file, selectedRecord)
              }
              onRemove={(file) =>
                handleSerialNumFileRemove2(file, selectedRecord)
              }
              onPreview={(file) => {
                if (file.status === "done") {
                  previewFile(
                    file,
                    DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
                    `${DOCUMENT_LIBRARIES.Scrap_Doc_Dir_PreFix + id}`,
                    DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
                  );
                } else if (intialFolderName != "") {
                  if (isEditMode == true) {
                    previewFile(
                      file,
                      DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
                      `${DOCUMENT_LIBRARIES.Scrap_Doc_Dir_PreFix + id}`,
                      DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
                    );
                  } else {
                    previewFile(
                      file,
                      DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
                      `${intialFolderName}`,
                      DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
                    );
                  }
                }
              }}
            >
              <Button
                icon={<FontAwesomeIcon icon={faFileUpload} />}
                disabled={isViewMode}
              >
                Upload Document
              </Button>
            </Upload>
          )}
        </Modal>

        <Modal
          title="Serial Numbers"
          open={isModalVisible}
          onCancel={() => setIsModalVisible(false)}
          footer={null}
        >
          <Table
            dataSource={serialApiNumData}
            rowKey="SerialNumId"
            pagination={{ pageSize: 5 }} // Set pagination with 5 items per page
          >
            {/* <Table.Column
              title="Serial Number ID"
              dataIndex="SerialNumId"
              key="SerialNumId"
            />
            <Table.Column
              title="Scrap Details ID"
              dataIndex="ScrapDetailsId"
              key="ScrapDetailsId"
            /> */}
            <Table.Column
              title="No."
              key="index"
              render={(_, __, index) => index + 1} // Index starts from 1
            />
            <Table.Column
              title="Serial Number"
              dataIndex="SerialNumText"
              key="SerialNumText"
            />
          </Table>
        </Modal>
      </Form>
      <Spin spinning={mastersIsLoading || loading} fullscreen />
    </>
  );
};

export default ScrapTicketForm;
