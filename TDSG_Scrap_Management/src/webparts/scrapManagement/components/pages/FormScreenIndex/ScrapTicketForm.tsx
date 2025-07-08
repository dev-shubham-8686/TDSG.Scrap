import React, { useEffect, useRef, useState } from "react";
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
  FormInstance,
  Tooltip,
  AutoComplete,
} from "antd";
import { FileTextOutlined, UploadOutlined } from "@ant-design/icons";
const { Option } = Select;
import { v4 as uuidv4 } from "uuid"; // For generating unique IDs
import {
  faDownload,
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
import DeleteFileModal from "../../common/deleteFileModal";
import { WebPartContext } from "../../../context/webpartContext";
import {
  downloadExcelFile,
  generateShortFilename,
  getBase64,
} from "../../../api/utility/utility";
import { useGetSerialNumByScrapDetailsId } from "../../../api/query/getSerialNumByScrapDetailsId";
import {
  DeleteSerialFileModel,
  IDocValues,
  SerialNumMasterModel,
} from "./ScrapMasterInterface";
import { IGetCurrentApproverTask } from "../../../api/query/getCurrentApproverTask";
import { validateSerialFile } from "../../common/serialFileHelper";
import { useExportExcelSerialSample } from "../../../api/query/getExportExcelSerialSample";
import { useGetAutocompleteMaterial } from "../../../api/query/getAutocompleteMaterial";
import DeleteModal from "../../common/deleteModal";
import { useDownloadSerialNumbers } from "../../../api/query/getDownloadSerialNumber";
import { useWatch } from "antd/es/form/Form";

interface IScrapTicketFormProps {
  form: FormInstance<any>;
  scrapDetails: any;
  setScrapDetails: any;
  reUseScrapDetail: any;
  setReUseScrapDetail: any;
  isEditMode: boolean;
  isViewMode: boolean;
  onFinish: (values: any) => Promise<void>;
  handleUpload: any;
  handleRemove: any;
  fileList: any;
  intialFolderName: any;
  id?: string | null | undefined;
  categoryEvent?: string | null;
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
  currentApproverTask?: IGetCurrentApproverTask | null;
  existingScrapMaster: any;
  isApproverRequest: any;
  docValues: IDocValues;
  IsSapReversal?: boolean | null;
  underAmmendment?: boolean;
}

interface ProductLineMasterSelView {
  ProductLineId: number;
  ProductLineName?: string | null;
  ProductLineCode?: string | null;
  PlantCodeId?: number | null;
  IsDeleted?: boolean | null;
}

interface SAPMasterSelView {
  SAPId: number;
  SAPName?: string | null;
  PlantCodeId?: number | null;
  IsDeleted?: boolean | null;
}

type AutoCompleteField = "Description" | "MaterialCode";

interface AutoCompleteOptions {
  [scrapDetailsId: number]: {
    Description?: any[];
    MaterialCode?: any[];
  };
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
  currentApproverTask,
  existingScrapMaster,
  isApproverRequest,
  docValues,
  IsSapReversal,
  underAmmendment,
}) => {
  const { data: masters, isLoading: mastersIsLoading } =
    useScrapMasterSelection();

  const [options, setOptions] = useState<AutoCompleteOptions>({});
  const [reUseOptions, setReUseOptions] = useState<AutoCompleteOptions>({});
  const plantCodeId = useWatch("PlantCodeId", form);
  const user = React.useContext(UserContext);
  const [loading, setLoading] = React.useState<boolean>(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [errorModalVisible, setErrorModalVisible] = useState(false);
  const [currentErrorText, setCurrentErrorText] = useState("");
  const [selectedMaterialTypeName, setSelectedMaterialTypeName] =
    React.useState<string | null>(null);
  const webPartContext = React.useContext(WebPartContext);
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

  const [isModalVisible, setIsModalVisible] = React.useState<boolean>(false);
  const [serialApiNumData, setSerialApiNumData] = React.useState<any[]>([]);

  const [isUploadModalVisible, setIsUploadModalVisible] =
    useState<boolean>(false);
  const [selectedRecord, setSelectedRecord] = useState<any>(null);
  const isReUseMaterial = Form.useWatch("IsReUseMaterial", form);
  const [showOtherMovement, setShowOtherMovement] = useState(false);
  const [showOtherCategory, setShowOtherCategory] = useState(false);
  const [showOtherSubCategory, setShowOtherSubCategory] = useState(false);

  const selectedMovementTypeId = Form.useWatch("MovementTypeId", form);

  const isAssetCWIP = !!masters?.MovementTypeMasterSelView.find(
    (c) =>
      c.MovementTypeId === selectedMovementTypeId &&
      c.MovementTypeName === "Asset (CWIP) Posting"
  );
  const [filteredProductLines, setFilteredProductLines] = useState<
    ProductLineMasterSelView[]
  >([]);

  const [filteredSAPArea, setfilteredSAPArea] = useState<SAPMasterSelView[]>(
    []
  );

  React.useEffect(() => {
    // Ensure the state updates when form data is set
    const selectedMovementTypeId = form.getFieldValue("MovementTypeId");

    if (selectedMovementTypeId !== undefined) {
      setShowOtherMovement(selectedMovementTypeId === -1);
    }

    const selectedCategoryId = form.getFieldValue("CategoryId");

    if (selectedCategoryId !== undefined) {
      setShowOtherCategory(selectedCategoryId === -1);
    }

    const selectedSubCategoryId = form.getFieldValue("SubCategoryId");

    if (selectedSubCategoryId !== undefined) {
      setShowOtherSubCategory(selectedSubCategoryId === -1);
    }
  }, [
    form.getFieldValue("MovementTypeId"),
    form.getFieldValue("CategoryId"),
    form.getFieldValue("SubCategoryId"),
  ]); // Depend directly on the form field

  const prevPlantCodeId = useRef<number | null>(null);

  useEffect(() => {
    const filtered = masters?.ProductLineMasterSelView.filter(
      (p) => p.PlantCodeId === plantCodeId
    );
    setFilteredProductLines(filtered || []);

    const filteredSAP = masters?.SAPMasterSelView.filter(
      (p) => p.PlantCodeId === plantCodeId
    );
    setfilteredSAPArea(filteredSAP || []);

    const isPlantChanged = prevPlantCodeId.current !== plantCodeId;

    if (isPlantChanged && !isEditMode) {
      form.setFieldsValue({
        ProductionLineId: null,
      });
    }

    if (isPlantChanged) {
      setScrapDetails((prev: any) =>
        prev.map((item: any) => ({
          ...item,
          SAPAreaId: null,
          MaterialCode: null,
          Description: null,
        }))
      );

      setReUseScrapDetail((prev: any) =>
        prev.map((item: any) => ({
          ...item,
          SAPAreaId: null,
          MaterialCode: null,
          Description: null,
        }))
      );

      setOptions({});
      setReUseOptions({});
    }
    prevPlantCodeId.current = plantCodeId;
  }, [plantCodeId, masters, isEditMode]);

  const materialTypeId = Form.useWatch("MaterialTypeId", form);

  React.useEffect(() => {
    const selectedMaterialType = masters?.MaterialTypeMasterSelView?.filter(
      (c) => !c.IsDeleted || c.MaterialTypeId === materialTypeId
    ).find((item) => item.MaterialTypeId === materialTypeId);

    setSelectedMaterialTypeName(selectedMaterialType?.MaterialTypeName ?? null);
  }, [materialTypeId, masters]);

  React.useEffect(() => {
    console.log(options, reUseOptions);
  }, [options, reUseOptions]);

  useEffect(() => {
    if (selectedMaterialTypeName === "FOC RM") {
      form.setFieldsValue({ IsReadAttachedDoc: true });
    }
  }, [selectedMaterialTypeName]);

  const handleMovementTypeChange = (value: any) => {
    setShowOtherMovement(value === -1);
    if (value !== -1) {
      form.setFieldsValue({ MovementTypeMaster_Other: null }); // Reset field if not "Other"
    }
  };

  const handleSubCategoryChange = (value: any) => {
    setShowOtherSubCategory(value === -1);
    if (value !== -1) {
      form.setFieldsValue({ SubCategory_Other: null }); // Reset field if not "Other"
    }
  };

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

  const useDeleteScrapDetailsMutation = useDeleteScrapDetails();

  const useDeleteReUseScrapDetailsMutation = useDeleteReUseScrapDetails();

  const useExportExcelSerialSampleMutation = useExportExcelSerialSample();

  const useDownloadSerialNumber = useDownloadSerialNumbers();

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

  const handleExportExcelSerialSample = (): void => {
    setLoading(true);
    useExportExcelSerialSampleMutation
      .mutateAsync()
      .then((data) => {
        setLoading(false);
        const fileName = generateShortFilename();
        downloadExcelFile(data.Data, fileName);
        void displayjsx.showSuccess("File downloaded successfully.");
      })
      .catch((err) => {
        setLoading(false);
      });
  };

  const handleDownloadSerialNumber = async (record: any) => {
    try {
      setLoading(true);
      const data = await useDownloadSerialNumber.mutateAsync(
        record.ScrapDetailsId
      );

      const fileName = generateShortFilename();
      downloadExcelFile(data.Data, fileName);
      void displayjsx.showSuccess("File downloaded successfully.");
    } catch (error) {
      console.error("Error fetching serial numbers:", error);
    } finally {
      setLoading(false);
    }
  };

  //#region Form Category And Handle Changes

  const availableSubCategories = masters?.SubCategoryMasterSelView || [];
  const [selectedCategory, setSelectedCategory] = useState<number | null>(null);
  const [filteredSubCategories, setFilteredSubCategories] = useState<any[]>([]);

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
    if (categoryEvent) {
      setSelectedCategory(parseInt(categoryEvent));
      const filtered = availableSubCategories.filter(
        (sub) => sub.CategoryId === parseInt(categoryEvent)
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
      PlantNameId: selectedPlant?.PlantCodeId || null,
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

    setShowOtherCategory(value === -1);
    if (value !== -1) {
      form.setFieldsValue({ Category_Other: null }); // Reset field if not "Other"
      form.setFieldsValue({ SubCategory_Other: null });
    }
  };

  const handleProductionLineChange = (value: number) => {
    const selectedLine = masters?.ProductLineMasterSelView.find(
      (item) => item.ProductLineId === value
    );

    const plantId = selectedLine?.PlantCodeId;

    form.setFieldsValue({
      PlantCodeId: plantId || null,
      PlantNameId: plantId || null,
    });
  };

  //#endregion

  //#region ScrapDetails Handlers

  const [numRows, setNumRows] = useState<number>(1);

  const handleAddRow = () => {
    const rowsToAdd = numRows > 0 ? numRows : 0; // Ensure at least one row is added
    const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
      ScrapDetailsId: uuidv4(),
      ScrapId: 0,
      MaterialId: null,
      Description: null,
      MaterialCode: null,
      Quantity: null,
      UOM: null,
      SAPAreaId: null,
      GlCode: null,
      Memo: null,
      IsNew: true,
      ScrapMasterDetailsAttachmentView: [],
      IsFileUpload: null,
      IsSerialAdd: null,
      IsSerialValidated: false,
    }));
    setScrapDetails([...scrapDetails, ...newRows]);
    setNumRows(1);
  };

  const handleDelete = (id: string): void => {
    setLoading(true);
    useDeleteScrapDetailsMutation
      .mutateAsync(id)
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

  const handleDeleteRow = async (
    id: number,
    ScrapId: number,
    IsNew: boolean
  ) => {
    const confirm = await DeleteModal(
      "Are you sure you want to delete this scrap detail?"
    );
    if (confirm) {
      if (!IsNew && ScrapId > 0) {
        handleDelete(id.toString());
      } else {
        setScrapDetails(
          scrapDetails.filter((row: any) => row.ScrapDetailsId !== id)
        );
      }
    }
  };

  const mapSerialNumFilesAttachments = (attachments: any): any[] => {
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
    }
  };

  const handleSerialNumFileUpload2 = async (file: any, record: any) => {
    const uniqueFileName = `${file.name.split(".")[0]}_${Date.now()}.${file.name
      .split(".")
      .pop()}`;

    const serialFileList = record.ScrapMasterDetailsAttachmentView || [];

    if (!validateSerialFile(file, serialFileList, uniqueFileName, displayjsx)) {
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
          await checkAndCreateFolder(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );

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
      } else {
      }

      const folderName = intialFolderName;

      const uploadFileItem = file; // Process only the new file
      if (uploadFileItem) {
        try {
          setLoading(true);
          // Check and create folder if necessary
          await checkAndCreateFolder(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );

          // Upload the file
          await uploadFile(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            uploadFileItem,
            uniqueFileName,
            DOCUMENT_LIBRARIES.Scrap_Details_SerialNumAttachment
          );
          // If no duplicate, add the file to the fileList directly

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

  const [numReuseScrapRows, setNumReuseScrapRows] = useState<number>(1);

  const handleAddReUseScrapRow = () => {
    const rowsToAdd = numReuseScrapRows > 0 ? numReuseScrapRows : 0; // Ensure at least one row is added
    const newRows = Array.from({ length: rowsToAdd }, (_, index) => ({
      ReUseScrapDetailsId: uuidv4(),
      ScrapId: 0,
      MaterialId: null,
      Description: null,
      MaterialCode: null,
      Quantity: null,
      UOM: null,
      SAPAreaId: null,
      GlCode: null,
      Memo: null,
      IsNew: true,
    }));
    setReUseScrapDetail([...reUseScrapDetail, ...newRows]);
    setNumReuseScrapRows(1);
  };

  const handleReUseScrapDelete = (id: string): void => {
    setLoading(true);
    useDeleteReUseScrapDetailsMutation
      .mutateAsync(id)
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

  const handleReUseScrapDeleteRow = async (
    id: number,
    ReUseScrapDetailsId: number,
    IsNew: boolean
  ) => {
    const confirm = await DeleteModal(
      "Are you sure you want to delete this reuse scrap detail?"
    );

    if (confirm) {
      if (!IsNew && ReUseScrapDetailsId > 0) {
        handleReUseScrapDelete(id.toString());
      } else {
        setReUseScrapDetail(
          reUseScrapDetail.filter((row: any) => row.ReUseScrapDetailsId !== id)
        );
      }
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

  //#region SerailNum Handlers

  interface ScrapDetailsCurrentSelectionModel {
    ScrapDetailsId: string;
    Quantity: string;
  }

  const [isSerialModalVisible, setIsSerialModalVisible] = useState(false);
  const [scrapDetailsCurrentSelection, setScrapDetailsCurrentSelection] =
    useState<ScrapDetailsCurrentSelectionModel | null>(null);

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
  };

  //#endregion

  //#region Table columns for Scrap Details

  const mutationOfUseGetAutocompleteMaterial = useGetAutocompleteMaterial();

  const handleSearch = async (value: any, field: string, id: number) => {
    if (!value) return;

    const plantCodeId = form.getFieldValue("PlantCodeId") ?? null;

    if (!plantCodeId) {
      void displayjsx.showErrorMsg("Please select Plant Code.");
      return false;
    }

    setLoading(true);
    try {
      const params =
        field === "MaterialCode"
          ? { materialCode: value, materialDescription: null, plantCodeId }
          : { materialCode: null, materialDescription: value, plantCodeId };

      const response = await mutationOfUseGetAutocompleteMaterial.mutateAsync(
        params
      );

      // setOptions((prev) => ({
      //   ...prev,
      //   [id]: response.Data.map((item: any) => ({
      //     value: item.MaterialId, // Store MaterialId as the value (FK)
      //     label:
      //       field === "MaterialCode"
      //         ? item.MaterialCode
      //         : item.MaterialDescription, // Display the name/description
      //     item,
      //   })),
      // }));

      setOptions((prev) => ({
        ...prev,
        [id]: {
          ...prev[id],
          [field]: response.Data.map((item: any) => ({
            label:
              field === "MaterialCode"
                ? item.MaterialCode
                : item.MaterialDescription,
            value: item.MaterialId,
            item,
          })),
        },
      }));
    } catch (error) {
      console.error("Autocomplete fetch error:", error);
    }
    setLoading(false);
  };

  const handleReuseSearch = async (value: any, field: string, id: number) => {
    if (!value) return;
    const plantCodeId = form.getFieldValue("PlantCodeId") ?? null;

    if (!plantCodeId) {
      void displayjsx.showErrorMsg("Please select Plant Code.");
      return false;
    }
    setLoading(true);
    try {
      const params =
        field === "MaterialCode"
          ? { materialCode: value, materialDescription: null, plantCodeId }
          : { materialCode: null, materialDescription: value, plantCodeId };

      const response = await mutationOfUseGetAutocompleteMaterial.mutateAsync(
        params
      );

      // setReUseOptions((prev) => ({
      //   ...prev,
      //   [id]: response.Data.map((item: any) => ({
      //     value: item.MaterialId, // Store MaterialId as the value (FK)
      //     label:
      //       field === "MaterialCode"
      //         ? item.MaterialCode
      //         : item.MaterialDescription, // Display the name/description
      //     item,
      //   })),
      // }));

      setReUseOptions((prev) => ({
        ...prev,
        [id]: {
          ...prev[id],
          [field]: response.Data.map((item: any) => ({
            label:
              field === "MaterialCode"
                ? item.MaterialCode
                : item.MaterialDescription,
            value: item.MaterialId,
            item,
          })),
        },
      }));
    } catch (error) {
      console.error("Autocomplete fetch error:", error);
    }
    setLoading(false);
  };

  const handleSelect = (
    MaterialId: any,
    field: AutoCompleteField,
    id: number
  ) => {
    const selectedItem = options[id]?.[field]?.find(
      (opt) => opt.value === MaterialId
    )?.item;

    if (selectedItem) {
      setScrapDetails(
        scrapDetails.map((row: any) =>
          row.ScrapDetailsId === id
            ? {
                ...row,
                MaterialId: selectedItem.MaterialId, // Store FK in state
                MaterialCode: selectedItem.MaterialCode,
                Description: selectedItem.MaterialDescription,
                UOM: selectedItem.UOM,
              }
            : row
        )
      );
    }
  };

  const handleReuseSelect = (
    MaterialId: any,
    field: AutoCompleteField,
    id: number
  ) => {
    const selectedItem = reUseOptions[id]?.[field]?.find(
      (opt) => opt.value === MaterialId
    )?.item;

    if (selectedItem) {
      setReUseScrapDetail(
        reUseScrapDetail.map((row: any) =>
          row.ReUseScrapDetailsId === id
            ? {
                ...row,
                MaterialId: selectedItem.MaterialId,
                MaterialCode: selectedItem.MaterialCode,
                Description: selectedItem.MaterialDescription,
                UOM: selectedItem.UOM,
              }
            : row
        )
      );
    }
  };

  const handleClear = (id: any) => {
    setScrapDetails(
      scrapDetails.map((row: any) =>
        row.ScrapDetailsId === id
          ? {
              ...row,
              MaterialId: null,
              MaterialCode: "",
              Description: "",
              UOM: "",
            }
          : row
      )
    );
  };

  const handleReuseClear = (id: any) => {
    setReUseScrapDetail(
      reUseScrapDetail.map((row: any) =>
        row.ReUseScrapDetailsId === id
          ? {
              ...row,
              MaterialId: null,
              MaterialCode: "",
              Description: "",
              UOM: "",
            }
          : row
      )
    );
  };

  const columns = [
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Description
        </span>
      ),
      dataIndex: "Description",
      render: (Description: string, record: any) => (
        <AutoComplete
          style={{ width: "100%" }}
          options={options[record.ScrapDetailsId]?.Description || []}
          onSearch={(value) =>
            handleSearch(value, "Description", record.ScrapDetailsId)
          }
          onSelect={(value) =>
            handleSelect(value, "Description", record.ScrapDetailsId)
          }
          value={Description}
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
          allowClear
          onClear={() => handleClear(record.ScrapDetailsId)}
        >
          <Input
            placeholder="Enter Description"
            value={Description}
            onChange={(e) =>
              handleInputChange(
                e.target.value,
                "Description",
                record.ScrapDetailsId
              )
            }
          />
        </AutoComplete>
      ),
      width: 250,
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Material Code
        </span>
      ),
      dataIndex: "MaterialCode",
      render: (MaterialCode: string, record: any) => (
        <AutoComplete
          style={{ width: "100%" }}
          options={options[record.ScrapDetailsId]?.MaterialCode || []}
          onSearch={(value) =>
            handleSearch(value, "MaterialCode", record.ScrapDetailsId)
          }
          onSelect={(value) =>
            handleSelect(value, "MaterialCode", record.ScrapDetailsId)
          }
          value={MaterialCode}
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        >
          <Input
            placeholder="Enter Material Code"
            value={MaterialCode}
            onChange={(e) =>
              handleInputChange(
                e.target.value,
                "MaterialCode",
                record.ScrapDetailsId
              )
            }
            allowClear
            onClear={() => handleClear(record.ScrapDetailsId)}
          />
        </AutoComplete>
      ),
      width: 200,
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Quantity
        </span>
      ),
      dataIndex: "Quantity",
      render: (Quantity: any, record: any) => (
        <InputNumber
          style={{ width: "100%" }}
          precision={2}
          placeholder="Enter Quantity"
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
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
      width: 180,
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> UOM
        </span>
      ),
      width: 80,
      dataIndex: "UOM",
      render: (UOM: string, record: any) => <Input value={UOM} disabled />,
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> SAP Area
        </span>
      ),
      width: 90,
      dataIndex: "SAPAreaId",
      render: (SAPAreaId: any, record: any) => (
        <Select
          placeholder="Select SAP Area"
          popupMatchSelectWidth={false}
          value={SAPAreaId}
          showSearch
          optionFilterProp="children"
          onChange={(value) =>
            handleInputChange(value, "SAPAreaId", record.ScrapDetailsId)
          }
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        >
          {filteredSAPArea
            .filter((c) => !c.IsDeleted || c.SAPId === SAPAreaId)
            .map((item) => (
              <Option
                key={item.SAPId}
                value={item.SAPId}
                disabled={item.IsDeleted === true}
              >
                {item.SAPName}
              </Option>
            ))}
        </Select>
      ),
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Memo
        </span>
      ),
      dataIndex: "Memo",
      render: (Memo: any, record: any) => (
        <Input
          style={{ width: "100%" }}
          value={Memo}
          maxLength={100}
          onChange={(e) =>
            handleInputChange(e.target.value, "Memo", record.ScrapDetailsId)
          }
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        />
      ),
      width: 200,
    },
    {
      title: (
        <span>
          {selectedMaterialTypeName &&
            !["RM", "SFG", "FOC RM"].includes(selectedMaterialTypeName) && (
              <span style={{ color: "red" }}>*</span>
            )}{" "}
          Serial Numbers{" "}
          <Tooltip title="Download Sample File">
            <FileTextOutlined
              style={{ cursor: "pointer", marginLeft: 8 }}
              onClick={handleExportExcelSerialSample}
            />
          </Tooltip>
        </span>
      ),
      render: (text: string, record: any) => (
        <>
          <div style={{ display: "flex", alignItems: "center", gap: "8px" }}>
            {!record.IsSerialAdd ? (
              <Button
                title="Upload"
                className="action-btn"
                icon={<FontAwesomeIcon title="Upload" icon={faFileUpload} />}
                onClick={() => handleUploadModalOpen(record)}
                disabled={
                  isViewMode ||
                  (underAmmendment && !IsSapReversal) ||
                  selectedMaterialTypeName === "RM" ||
                  selectedMaterialTypeName === "FOC RM"
                }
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
                disabled={
                  isViewMode ||
                  (underAmmendment && !IsSapReversal) ||
                  selectedMaterialTypeName === "RM" ||
                  selectedMaterialTypeName === "FOC RM"
                }
              />
            )}

            {!record.IsNew && (
              <Button
                title="View"
                className="action-btn"
                icon={<FontAwesomeIcon title="View" icon={faEye} />}
                onClick={() => handleView(record)}
                disabled={
                  selectedMaterialTypeName === "RM" ||
                  selectedMaterialTypeName === "FOC RM"
                }
              />
            )}

            {!record.IsNew && (
              <Button
                title="Download"
                className="action-btn"
                icon={<FontAwesomeIcon title="Download" icon={faDownload} />}
                onClick={() => handleDownloadSerialNumber(record)}
                disabled={
                  selectedMaterialTypeName === "RM" ||
                  selectedMaterialTypeName === "FOC RM"
                }
              />
            )}
          </div>
        </>
      ),
      width: 150,
    },
    {
      title: "Status",
      render: (text: any, record: any) => {
        const status = record.ValidationStatus;
        const isValidated = status === "Validated";
        const isInProgress = status === "ValidationInProgress";

        const getColor = () => {
          if (isValidated) return "green";
          if (isInProgress) return "orange";
          return "red";
        };

        const showErrorLink =
          !isValidated && !isInProgress && record.ValidationErrors;

        return (
          <div style={{ display: "flex", alignItems: "center", gap: 8 }}>
            {status ? (
              <>
                <span
                  style={{
                    color: getColor(),
                    fontWeight: "bold",
                    border: `1px solid ${getColor()}`,
                    padding: "2px 6px",
                    borderRadius: 4,
                  }}
                >
                  {status}
                </span>

                {showErrorLink && (
                  <a
                    style={{
                      color: "red",
                      cursor: "pointer",
                      textDecoration: "underline",
                    }}
                    onClick={() => {
                      setCurrentErrorText(record.ValidationErrors);
                      setErrorModalVisible(true);
                    }}
                  >
                    Errors
                  </a>
                )}
              </>
            ) : (
              <span>-</span>
            )}
          </div>
        );
      },
      width: 200,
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
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        />
      ),
      width: 5,
    },
  ];
  //#endregion

  const reuse_scrap_section_columns = [
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Description
        </span>
      ),
      dataIndex: "Description",
      render: (Description: string, record: any) => (
        <AutoComplete
          style={{ width: "95%" }}
          options={reUseOptions[record.ReUseScrapDetailsId]?.Description || []}
          onSearch={(value) =>
            handleReuseSearch(value, "Description", record.ReUseScrapDetailsId)
          }
          onSelect={(value) =>
            handleReuseSelect(value, "Description", record.ReUseScrapDetailsId)
          }
          value={Description}
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
          allowClear
          onClear={() => handleReuseClear(record.ReUseScrapDetailsId)}
        >
          <Input
            placeholder="Enter Description"
            value={Description}
            onChange={(e) =>
              handleReUseScrapInputChange(
                e.target.value,
                "Description",
                record.ReUseScrapDetailsId
              )
            }
          />
        </AutoComplete>
      ),
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Material Code
        </span>
      ),
      dataIndex: "MaterialCode",
      render: (MaterialCode: string, record: any) => (
        <AutoComplete
          style={{ width: "95%" }}
          options={reUseOptions[record.ReUseScrapDetailsId]?.MaterialCode || []}
          onSearch={(value) =>
            handleReuseSearch(value, "MaterialCode", record.ReUseScrapDetailsId)
          }
          onSelect={(value) =>
            handleReuseSelect(value, "MaterialCode", record.ReUseScrapDetailsId)
          }
          value={MaterialCode}
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        >
          <Input
            placeholder="Enter Material Code"
            value={MaterialCode}
            onChange={(e) =>
              handleReUseScrapInputChange(
                e.target.value,
                "MaterialCode",
                record.ReUseScrapDetailsId
              )
            }
            allowClear
            onClear={() => handleReuseClear(record.ReUseScrapDetailsId)}
          />
        </AutoComplete>
      ),
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Quantity
        </span>
      ),
      dataIndex: "Quantity",
      render: (Quantity: any, record: any) => (
        <InputNumber
          style={{ width: "95%" }}
          precision={2}
          placeholder="Enter Quantity"
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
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
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> UOM
        </span>
      ),
      width: 150,
      dataIndex: "UOM",
      render: (UOM: any, record: any) => <Input value={UOM} disabled />,
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> SAP Area
        </span>
      ),
      width: 150,
      dataIndex: "SAPAreaId",
      render: (SAPAreaId: any, record: any) => (
        <Select
          placeholder="Select SAP Area"
          popupMatchSelectWidth={false}
          value={SAPAreaId}
          showSearch
          optionFilterProp="children"
          onChange={(value) =>
            handleReUseScrapInputChange(
              value,
              "SAPAreaId",
              record.ReUseScrapDetailsId
            )
          }
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        >
          {filteredSAPArea
            .filter((c) => !c.IsDeleted || c.SAPId === SAPAreaId)
            .map((item) => (
              <Option
                key={item.SAPId}
                value={item.SAPId}
                disabled={item.IsDeleted === true}
              >
                {item.SAPName}
              </Option>
            ))}
        </Select>
      ),
    },
    {
      title: (
        <span>
          <span style={{ color: "red" }}>*</span> Memo
        </span>
      ),
      dataIndex: "Memo",
      render: (Memo: any, record: any) => (
        <Input
          style={{ width: "95%" }}
          value={Memo}
          maxLength={100}
          onChange={(e) =>
            handleReUseScrapInputChange(
              e.target.value,
              "Memo",
              record.ReUseScrapDetailsId
            )
          }
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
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
          disabled={isViewMode || (underAmmendment && !IsSapReversal)}
        />
      ),
    },
  ];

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
              rules={[{ required: selectedMaterialTypeName !== "FOC RM" }]}
            >
              <Select
                style={{ width: "95%" }}
                placeholder="Select Movement Type"
                disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                onChange={handleMovementTypeChange}
                showSearch
                optionFilterProp="children"
              >
                {masters?.MovementTypeMasterSelView.filter(
                  (c) =>
                    !c.IsDeleted ||
                    c.MovementTypeId === existingScrapMaster?.MovementTypeId
                ).map((item) => (
                  <Option key={item.MovementTypeId} value={item.MovementTypeId}>
                    {item.MovementTypeName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
            {showOtherMovement && (
              <Form.Item
                label="Other Movement Type"
                name="MovementTypeMaster_Other"
                rules={[
                  {
                    required: true,
                    message: "Other Movement Type is a required field.",
                  },
                ]}
              >
                <Input
                  placeholder="Enter Other Movement Type"
                  disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                />
              </Form.Item>
            )}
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
                showSearch
                optionFilterProp="children"
              >
                {masters?.CategoryMasterSelView.filter(
                  (c) =>
                    !c.IsDeleted ||
                    c.CategoryId === existingScrapMaster?.CategoryId
                ).map((item) => (
                  <Option key={item.CategoryId} value={item.CategoryId}>
                    {item.CategoryName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
            {showOtherCategory && (
              <Form.Item
                label="Other Category"
                name="Category_Other"
                rules={[
                  {
                    required: true,
                    max: 100,
                  },
                ]}
              >
                <Input placeholder="Enter Category" disabled={isViewMode} />
              </Form.Item>
            )}
          </Col>

          <Col span={6}>
            <Form.Item
              label="Sub Category"
              name="SubCategoryId"
              rules={[
                ({ getFieldValue }) => ({
                  required:
                    selectedMaterialTypeName !== "FOC RM" &&
                    filteredSubCategories?.length > 0, // Required only if subcategories exist
                  message: "Sub Category is required",
                }),
              ]}
            >
              <Select
                placeholder="Select SubCategory"
                style={{ width: "95%" }}
                onChange={handleSubCategoryChange}
                disabled={!selectedCategory || isViewMode}
                showSearch
                optionFilterProp="children"
              >
                {filteredSubCategories
                  ?.filter(
                    (c) =>
                      !c.IsDeleted ||
                      c.SubCategoryId === existingScrapMaster?.SubCategoryId
                  )
                  .map((item) => (
                    <Option key={item.SubCategoryId} value={item.SubCategoryId}>
                      {item.SubCategoryName}
                    </Option>
                  ))}
              </Select>
            </Form.Item>
            {showOtherSubCategory && (
              <Form.Item
                label="Other SubCategory"
                name="SubCategory_Other"
                rules={[
                  {
                    required: true,
                    max: 100,
                  },
                ]}
              >
                <Input placeholder="Enter SubCategory" disabled={isViewMode} />
              </Form.Item>
            )}
          </Col>
          <Col span={6}>
            <Form.Item
              label="Plant Code"
              name="PlantCodeId"
              rules={[{ required: true }]}
            >
              <Select
                onChange={handlePlantCodeChange}
                style={{ width: "95%" }}
                placeholder="Select Plant Code"
                disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                showSearch
                optionFilterProp="children"
              >
                {masters?.PlantCodeMasterSelView.filter(
                  (c) =>
                    !c.IsDeleted ||
                    c.PlantCodeId === existingScrapMaster?.PlantCodeId
                ).map((item) => (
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
                disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                showSearch
                optionFilterProp="children"
              >
                {masters?.PlantCodeMasterSelView.filter(
                  (c) =>
                    !c.IsDeleted ||
                    c.PlantCodeId === existingScrapMaster?.PlantCodeId
                ).map((item) => (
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
                showSearch
                optionFilterProp="children"
                onChange={handleProductionLineChange}
              >
                {filteredProductLines
                  .filter(
                    (c) =>
                      !c.IsDeleted ||
                      c.ProductLineId === form.getFieldValue("ProductionLineId")
                  )
                  .map((item) => (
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
                showSearch
                optionFilterProp="children"
              >
                {masters?.MaterialTypeMasterSelView.filter(
                  (c) =>
                    !c.IsDeleted ||
                    c.MaterialTypeId === existingScrapMaster?.MaterialTypeId
                ).map((item) => (
                  <Option key={item.MaterialTypeId} value={item.MaterialTypeId}>
                    {item.MaterialTypeName}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          {!isAssetCWIP && (
            <>
              <Col span={6}>
                <Form.Item
                  label="GL Code"
                  name="GlCode"
                  rules={[
                    {
                      required: selectedMaterialTypeName !== "FOC RM",
                      max: 100,
                    },
                  ]}
                >
                  <Input
                    style={{ width: "95%" }}
                    disabled={isViewMode}
                    placeholder="Gl Code"
                  />
                </Form.Item>
              </Col>
            </>
          )}
          {isAssetCWIP && (
            <Col span={6}>
              <Form.Item
                label="CWIP Code"
                name="CivicCode"
                rules={[
                  { required: selectedMaterialTypeName !== "FOC RM", max: 15 },
                ]}
              >
                <Input
                  style={{ width: "95%" }}
                  disabled={isViewMode}
                  placeholder="CWIP Code"
                />
              </Form.Item>
            </Col>
          )}
        </Row>
        <Row gutter={16}>
          {!isAssetCWIP && (
            <>
              <Col span={6}>
                <Form.Item
                  label="Cost Center"
                  name="CostCenter"
                  rules={[
                    {
                      required: selectedMaterialTypeName !== "FOC RM",
                      max: 100,
                    },
                  ]}
                >
                  <Input
                    style={{ width: "95%" }}
                    disabled={isViewMode}
                    placeholder="Cost Center"
                  />
                </Form.Item>
              </Col>
            </>
          )}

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
          <Col span={12}>
            <Row gutter={[16, 16]} justify="space-between">
              <Col span={8}>
                <Form.Item
                  label="ReUse Material"
                  name="IsReUseMaterial"
                  valuePropName="checked"
                >
                  <Switch disabled={isViewMode} />
                </Form.Item>
              </Col>
              <Col span={8}>
                <Form.Item
                  label="QC Approval Required"
                  name="IsQcApproval"
                  valuePropName="checked"
                >
                  <Switch disabled={isViewMode || underAmmendment} />
                </Form.Item>
              </Col>
              <Col span={8}>
                <Form.Item
                  label="Read Attached Document"
                  name="IsReadAttachedDoc"
                  valuePropName="checked"
                >
                  <Switch
                    disabled={
                      isViewMode || selectedMaterialTypeName === "FOC RM"
                    }
                    checked={
                      selectedMaterialTypeName === "FOC RM"
                        ? true
                        : form.getFieldValue("IsReadAttachedDoc")
                    }
                    onChange={(checked) => {
                      form.setFieldsValue({ IsReadAttachedDoc: checked });
                    }}
                  />
                </Form.Item>
              </Col>
            </Row>
          </Col>
        </Row>
        <Row gutter={16}>
          <Col span={6}>
            <Form.Item
              label={
                <span>
                  <Form.Item noStyle shouldUpdate>
                    {({ getFieldValue }) =>
                      getFieldValue("IsReadAttachedDoc") ? (
                        <span style={{ color: "red" }}>*</span>
                      ) : null
                    }
                  </Form.Item>{" "}
                  Attachments
                </span>
              }
              name="ScrapMasterAttachmentAdds"
              rules={[
                ({ getFieldValue }) => ({
                  validator(_, value) {
                    if (
                      getFieldValue("IsReadAttachedDoc") &&
                      fileList.length === 0
                    ) {
                      return Promise.reject(
                        new Error(
                          "Attachments are required when 'Read Attached Document' is enabled."
                        )
                      );
                    }
                    return Promise.resolve();
                  },
                }),
              ]}
            >
              <Upload
                style={{ width: "95%" }}
                multiple
                beforeUpload={handleUpload}
                onRemove={handleRemove}
                maxCount={5}
                disabled={isViewMode}
                fileList={
                  (isViewMode || isEditMode) &&
                  existingScrapMaster &&
                  (existingScrapMaster.UserId == user?.employeeId ||
                    existingScrapMaster.IsReadAttachedDoc)
                    ? fileList
                    : !isViewMode && !isEditMode
                    ? fileList
                    : []
                }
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
            <Row
              justify="space-between"
              align="middle"
              style={{ marginBottom: "16px" }}
            >
              <Col>
                <h4 style={{ color: "red" }}>Scrap Details</h4>
              </Col>

              <Col style={{ display: "flex", gap: "8px" }}>
                <Input
                  type="number"
                  min={1}
                  max={10}
                  onChange={(e) => {
                    let value = Number(e.target.value);

                    if (isNaN(value) || value < 1) {
                      value = 1;
                    } else if (value > 10) {
                      value = 10;
                    }

                    setNumRows(value);
                  }}
                  value={numRows === 0 ? "" : numRows}
                  placeholder="Number of Rows"
                  style={{ width: "200px" }}
                  disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                />
                <Button
                  type="primary"
                  onClick={handleAddRow}
                  disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                >
                  Add Rows
                </Button>
              </Col>
            </Row>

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
        {isReUseMaterial && (
          <Row gutter={16}>
            <Col span={24}>
              <Row
                justify="space-between"
                align="middle"
                style={{ marginBottom: "16px" }}
              >
                <Col>
                  <h4 style={{ color: "red" }}>ReuseScrap Details</h4>
                </Col>

                <Col style={{ display: "flex", gap: "8px" }}>
                  <Input
                    type="number"
                    max={10}
                    onChange={(e) => {
                      const value = Number(e.target.value);
                      if (value > 10) {
                        setNumReuseScrapRows(10);
                      } else {
                        setNumReuseScrapRows(value);
                      }
                    }}
                    value={numReuseScrapRows === 0 ? "" : numReuseScrapRows}
                    placeholder="Number of Rows"
                    style={{ width: "200px" }}
                    disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                  />
                  <Button
                    type="primary"
                    onClick={handleAddReUseScrapRow}
                    disabled={isViewMode || (underAmmendment && !IsSapReversal)}
                  >
                    Add Rows
                  </Button>
                </Col>
              </Row>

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
        )}

        {/* Modal for Managing Serial Numbers */}
        <Modal
          title="Add Serial Numbers"
          open={isSerialModalVisible}
          onOk={handleSave}
          onCancel={() => setIsSerialModalVisible(false)}
          maskClosable={false}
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
                      onChange={(e) => {
                        const value = e.target.value;

                        // Validation for max 20 characters and not empty
                        if (value.length > 50) {
                          void displayjsx.showErrorMsg(
                            `Serial Number ${
                              index + 1
                            } cannot exceed 50 characters!`
                          );
                          return;
                        }
                        handleSerialNumChange(serialNum.SerialNumId, value);
                      }}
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
          maskClosable={false}
        >
          {selectedRecord && (
            <Upload
              maxCount={1}
              fileList={mapSerialNumFilesAttachments(
                selectedRecord.ScrapMasterDetailsAttachmentView
              )}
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
          onCancel={() => {
            setIsModalVisible(false);
            setCurrentPage(1);
          }}
          footer={null}
          maskClosable={false}
        >
          <Table
            dataSource={serialApiNumData}
            rowKey="SerialNumId"
            pagination={{
              current: currentPage,
              pageSize,
              onChange: (page, pageSize) => {
                setCurrentPage(page);
                setPageSize(pageSize);
              },
            }}
          >
            <Table.Column
              title="No."
              key="index"
              render={(_, __, index) =>
                (currentPage - 1) * pageSize + index + 1
              }
            />
            <Table.Column
              title="Serial Number"
              dataIndex="SerialNumText"
              key="SerialNumText"
            />
          </Table>
        </Modal>
      </Form>
      <Modal
        title="Validation Errors"
        open={errorModalVisible}
        onCancel={() => setErrorModalVisible(false)}
        footer={null}
      >
        <ul style={{ color: "red" }}>
          {currentErrorText
            .split(/\\n|\n/)
            .filter((err) => err.trim() !== "")
            .map((err, idx) => (
              <li key={idx}>{err}</li>
            ))}
        </ul>
      </Modal>

      <Spin spinning={mastersIsLoading || loading} fullscreen />
    </>
  );
};

export default ScrapTicketForm;
