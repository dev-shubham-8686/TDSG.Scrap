import React, { useState } from "react";
import { Button, Form, Modal, Select, Spin, Tabs, TabsProps } from "antd";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCircleExclamation } from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";
import { LeftCircleFilled } from "@ant-design/icons";
import ScrapTicketForm from "./ScrapTicketForm";
import { UserContext } from "../../../context/userContext";
import { useScrapMasterAddOrUpdate } from "../../../api/command/scrapMasterAddOrUpdate";
import displayjsx from "../../../utils/displayjsx";
import {
  getScrapMasterById,
  useGetScrapMasterById,
} from "../../../api/query/getScrapMasterById";
import { WebPartContext } from "../../../context/webpartContext";
import { renameFolder } from "../../../api/utility/utility";
import {
  DOCUMENT_LIBRARIES,
  REQUEST_STATUS,
  WEB_URL,
} from "../../../GLOBAL_CONSTANT";
import { SPHttpClient } from "@microsoft/sp-http";
import { checkAndCreateFolder, uploadFile } from "../../../api/fileUploadApi";
import { useAddScrapMasterAttachment } from "../../../api/command/addScrapMasterAttchment";
import DeleteFileModal from "../../common/deleteFileModal";
import { useDeleteScrapMasterAttchment } from "../../../api/command/deleteScrapMasterAttchment";
import HistoryTab from "./HistoryTab";
import Workflow from "./WorkflowTab";
import { useGetScrapWorkFlow } from "../../../api/query/getScrapWorkFlow";
import WorkFlowButtons from "../../common/workFlowButtons";
import {
  IGetCurrentApproverTask,
  useGetCurrentApproverTask,
} from "../../../api/query/getCurrentApproverTask";
import { usePullBack } from "../../../api/command/actionPullBackRequest";
import { useUpdateApproveAskToAmend } from "../../../api/command/updateApproveAskToAmend";
import {
  AppUploadFileModel,
  DeleteSerialFileModel,
  IDocValues,
  ISubmitFormState,
  ReUseScrapMasterDetailsModel,
  ScrapMasterAttachmentModel,
  ScrapMasterDetailsAttachmentModel,
  ScrapMasterDetailsModel,
  SerialNumMasterModel,
} from "./ScrapMasterInterface";
import { useActionIgSaveOrSubmit } from "../../../api/command/actionIgSaveOrSubmit";
import {
  IPlantSelection,
  IQcMemberMasterView,
  useGetQcMembers,
} from "../../../api/query/getQcMembers";
import { useActionInsertDelegate } from "../../../api/command/actionInsertDelegate";

const { Option } = Select;

interface ScrapTicketMainProps {
  isViewMode: boolean;
}

const ScrapTicketMain: React.FC<ScrapTicketMainProps> = ({ isViewMode }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const webPartContext = React.useContext(WebPartContext);
  const user = React.useContext(UserContext);
  const { isFromMyRequest, isApproverRequest, isFromAllRequest } =
    location.state || {};

  console.log(
    "FromTabState:::",
    isFromMyRequest,
    isApproverRequest,
    isFromAllRequest
  );

  const { id } = useParams<{ id: string }>(); // For update/view mode
  const isEditMode = Boolean(id); // Check if we're in edit mode

  const [form] = Form.useForm();
  const [loading, setLoading] = React.useState<boolean>(false);

  const [approveerFlowData, setapproveerFlowData] = React.useState<any>([]);
  const [existingScrapMaster, setExistingScrapMaster] =
    React.useState<any>(null);
  const [currentApproverTask, setcurrentApproverTask] =
    React.useState<IGetCurrentApproverTask | null>(null);
  const [submitted, setsubmitted] = React.useState<boolean | null>(false);
  const [underAmmendment, setunderAmmendment] = React.useState(false);
  const [submitFormState, setSubmitFormState] =
    React.useState<ISubmitFormState>({
      IsSubmit: false,
      IsAmendReSubmitTask: false,
      SeqNumber: 0,
      SelectedUserId: null,
      IsNa: null,
    });

  const [docValues, setDocValues] = React.useState<IDocValues>({
    DocNumOne: null,
    DocNumTwo: null,
  });

  const [plantCodes, setPlantCodes] = useState<IPlantSelection[]>([]);
  const [employees, setEmployees] = useState<IQcMemberMasterView[]>([]);
  const [selectedPlant, setSelectedPlant] = useState<number | null>(null);
  const [selectedEmployee, setSelectedEmployee] = useState<number | null>(null);
  const [isModalVisible, setIsModalVisible] = useState(false);

  const useGetScrapWorkFlowMutation = useGetScrapWorkFlow();
  const useGetCurrentApproverTaskMutation = useGetCurrentApproverTask();
  const usePullBackMutation = usePullBack();
  const useUpdateApproveAskToAmendMutation = useUpdateApproveAskToAmend();
  const useScrapMasterAddOrUpdateMutation = useScrapMasterAddOrUpdate();
  const mutationOfUseGetScrapMasterById = useGetScrapMasterById();
  const useActionIgSaveOrSubmitMutation = useActionIgSaveOrSubmit();
  const useGetQcMembersMutation = useGetQcMembers();
  const useActionInsertDelegateMutation = useActionInsertDelegate();

  //#region SerailNumState
  const [serialNumList, setSerialNumList] = React.useState<
    SerialNumMasterModel[]
  >([]);

  const [deletedSerialNumList, setDeletedSerialNumList] = React.useState<
    SerialNumMasterModel[]
  >([]);

  const [deletedSerialFileList, setDeletedSerialFileList] = React.useState<
    DeleteSerialFileModel[]
  >([]);
  //#endregion

  //#region Form States
  const [isSaveClick, setIsSaveClick] = React.useState<boolean>(false);
  const [fileList, setFileList] = React.useState<AppUploadFileModel[]>([]);
  const [intialFolderName, setIntialFolderName] = React.useState<string>(
    `${user?.employeeId}_${Date.now().toString().slice(-6)}`
  );
  const [categoryEvent, setCategortyEvent] = React.useState<string | null>(
    null
  );

  const initialScrapDetails: ScrapMasterDetailsModel[] = [];

  const initialReUseScrapDetails: ReUseScrapMasterDetailsModel[] = [];

  const [scrapDetails, setScrapDetails] =
    useState<ScrapMasterDetailsModel[]>(initialScrapDetails);
  const [reUseScrapDetail, setReUseScrapDetail] = useState<
    ReUseScrapMasterDetailsModel[]
  >(initialReUseScrapDetails);

  //#endregion

  //#region Files Mapping

  const mapFiles = (
    fileList: AppUploadFileModel[]
  ): ScrapMasterAttachmentModel[] => {
    if (isEditMode) {
      // In edit mode, filter files where status is not 'done' (i.e., new files)
      return fileList
        .filter((fileObj) => fileObj.status == null) // Only new files are processed
        .map(
          (fileObj) =>
            ({
              DocumentName: fileObj.name,
              DocumentFilePath: fileObj.name, // You can adjust this if the actual file path differs
            } as ScrapMasterAttachmentModel)
        );
    } else {
      // In non-edit mode, map all files (create mode)
      return fileList.map(
        (fileObj) =>
          ({
            DocumentName: fileObj.name,
            DocumentFilePath: fileObj.name, // Map existing/new files for create mode
          } as ScrapMasterAttachmentModel)
      );
    }
  };

  const mapSerialNumFiles = (
    fileList: any[]
  ): ScrapMasterDetailsAttachmentModel[] => {
    // In non-edit mode, map all files (create mode)
    return fileList.map(
      (fileObj) =>
        ({
          ScrapDetailsAttachmentId: !fileObj.IsNew
            ? fileObj.ScrapDetailsAttachmentId
            : 0,
          ScrapDetailsId: !fileObj.IsNew ? fileObj.ScrapDetailsId : 0,
          DocumentName: fileObj.DocumentName,
          DocumentFilePath: fileObj.DocumentName, // Map existing/new files for create mode
          FileBaseString: fileObj.FileBaseString ?? null,
        } as ScrapMasterDetailsAttachmentModel)
    );
  };

  //#endregion

  //#region Form Submit

  // Open Modal
  const handleOpenModal = async () => {
    setSelectedEmployee(null);
    setSelectedPlant(null);
    setEmployees([]);
    setPlantCodes([]);
    setIsModalVisible(true);
    try {
      setLoading(true);
      const res = await useGetQcMembersMutation.mutateAsync();
      if (res.Data) {
        setEmployees(res.Data.QcMemberMasterViews);
        setPlantCodes(res.Data.PlantCodes);
      }
    } catch (err) {
      console.log(err);
    } finally {
      setLoading(false);
    }
  };

  const onSaveButton = () => {
    form
      .validateFields()
      .then(() => {
        Modal.confirm({
          title: "Are you sure you want to save the form?",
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
          onOk: () => {
            setIsSaveClick(true);
            setSubmitFormState({
              ...submitFormState,
              IsSubmit: false,
              IsAmendReSubmitTask: false,
            });
            form.submit(); // Trigger form submit programmatically if "Yes" is clicked
          },
        });
      })
      .catch((err) => {
        return false;
      });
  };

  const onSubmitButton = () => {
    form
      .validateFields()
      .then(() => {
        Modal.confirm({
          title: "Are you sure you want to submit the form?",
          icon: (
            <FontAwesomeIcon
              icon={faCircleExclamation}
              style={{ marginRight: "10px", marginTop: "5px" }}
            />
          ),
          //content: "Please confirm if you want to proceed.",
          okText: "Yes",
          cancelText: "No",
          okType: "primary",
          okButtonProps: { className: "btn btn-primary save-btn" },
          cancelButtonProps: { className: "btn-outline-primary no-btn" },
          onOk: async () => {
            setIsSaveClick(false);
            setSubmitFormState({
              ...submitFormState,
              IsSubmit: true,
              IsAmendReSubmitTask: false,
            });
            await handleOpenModal();
            //form.submit();
          },
        });
      })
      .catch((err) => {
        return false;
      });
  };

  const onReSubmitButton = () => {
    form
      .validateFields()
      .then(() => {
        Modal.confirm({
          title: "Are you sure you want to resubmit the form?",
          icon: (
            <FontAwesomeIcon
              icon={faCircleExclamation}
              style={{ marginRight: "10px", marginTop: "5px" }}
            />
          ),
          //content: "Please confirm if you want to proceed.",
          okText: "Yes",
          cancelText: "No",
          okType: "primary",
          okButtonProps: { className: "btn btn-primary save-btn" },
          cancelButtonProps: { className: "btn-outline-primary no-btn" },
          onOk: async () => {
            setIsSaveClick(false);
            setSubmitFormState({
              ...submitFormState,
              IsSubmit: true,
              IsAmendReSubmitTask: true,
            });
            await handleOpenModal();
            //form.submit();
          },
        });
      })
      .catch((err) => {
        return false;
      });
  };

  const onFinish = async (values: any) => {
    setLoading(true);
    await form
      .validateFields()
      .then(() => {
        console.log("done");
        debugger;
        const newScrapDetailsRecords = scrapDetails
          .filter((row) => row.IsNew)
          .map((row) => ({
            ScrapDetailsId: 0,
            ScrapId: 0,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOMId: row.UOMId,
            SAPAreaId: row.SAPAreaId,
            GlCode: row.GlCode,
            Memo: row.Memo,
            ScrapMasterDetailsAttachmentAdds:
              row.ScrapMasterDetailsAttachmentView
                ? mapSerialNumFiles(row.ScrapMasterDetailsAttachmentView)
                : [],
            SerialNumMasterAdds:
              serialNumList
                .filter(
                  (x) => x.IsNew && x.ScrapDetailsId == row.ScrapDetailsId
                )
                .map((x) => ({
                  SerialNumId: 0,
                  ScrapDetailsId: 0,
                  SerialNumText: x.SerialNumText,
                })) ?? [],
          }));

        const existingScrapDetailsRecords = scrapDetails
          .filter((row) => !row.IsNew)
          .map((row) => ({
            ScrapDetailsId: row.ScrapDetailsId,
            ScrapId: row.ScrapId,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOMId: row.UOMId,
            SAPAreaId: row.SAPAreaId,
            GlCode: row.GlCode,
            Memo: row.Memo,
            ScrapMasterDetailsAttachmentAdds:
              row.ScrapMasterDetailsAttachmentView
                ? mapSerialNumFiles(row.ScrapMasterDetailsAttachmentView)
                : [],
            SerialNumMasterAdds:
              serialNumList
                .filter((x) => x.ScrapDetailsId == row.ScrapDetailsId)
                .map((x) => ({
                  SerialNumId: x.IsNew ? 0 : x.SerialNumId,
                  ScrapDetailsId: x.ScrapDetailsId,
                  SerialNumText: x.SerialNumText,
                })) ?? [],
          }));

        const newReUseScrapDetailsRecords = reUseScrapDetail
          .filter((row) => row.IsNew)
          .map((row) => ({
            ReUseScrapDetailsId: 0,
            ScrapId: 0,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOMId: row.UOMId,
            SAPAreaId: row.SAPAreaId,
            GlCode: row.GlCode,
            Memo: row.Memo,
          }));

        const existingReUseScrapDetailsRecords = reUseScrapDetail
          .filter((row) => !row.IsNew)
          .map((row) => ({
            ReUseScrapDetailsId: row.ReUseScrapDetailsId,
            ScrapId: row.ScrapId,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOMId: row.UOMId,
            SAPAreaId: row.SAPAreaId,
            GlCode: row.GlCode,
            Memo: row.Memo,
          }));

        const allScrapDetailsRecords = [
          ...newScrapDetailsRecords,
          ...existingScrapDetailsRecords,
        ];

        const allReUseScrapDetailsRecords = [
          ...newReUseScrapDetailsRecords,
          ...existingReUseScrapDetailsRecords,
        ];

        //debugger;
        //apply validattion
        if (allScrapDetailsRecords) {
          const validateData: any = allScrapDetailsRecords;
          const allSerialNumbers = new Set(); // Store unique serial numbers for validation
          for (const x of validateData) {
            if (
              x.ScrapMasterDetailsAttachmentAdds != null &&
              x.ScrapMasterDetailsAttachmentAdds.length > 0
            ) {
              continue;
            }
            const ScrapDetailsId = x.ScrapDetailsId;
            const Description = x.Description;
            const quantityCount = x.Quantity;
            const serialNumCount = x.SerialNumMasterAdds?.length ?? 0;
            const deleteSerialNumCount =
              deletedSerialNumList.filter(
                (y) => y.ScrapDetailsId === ScrapDetailsId
              ).length ?? 0;

            // Case 1: Quantity is null but serial numbers exist
            if (
              (quantityCount == null || quantityCount == 0) &&
              serialNumCount > 0
              //|| deleteSerialNumCount > 0
            ) {
              void displayjsx.showErrorMsg(
                `Error in ${Description}: Quantity is required when serial numbers exist.`
              );
              return false;
            }

            // Case 2: Quantity is greater than 0, but serial numbers do not match
            if (quantityCount > 0 && serialNumCount > 0) {
              if (quantityCount !== serialNumCount) {
                void displayjsx.showErrorMsg(
                  `Error in ${Description}: Quantity (${quantityCount}) must match the number of serial numbers (${serialNumCount}).`
                );
                return false;
              }
            }

            // Case 3: Quantity exists, serial numbers exist, and some serial numbers are deleted
            if (
              quantityCount > 0 &&
              serialNumCount > 0 &&
              deleteSerialNumCount > 0
            ) {
              const totalCount = serialNumCount + deleteSerialNumCount;
              const remainCount = totalCount - deleteSerialNumCount;

              if (quantityCount !== remainCount) {
                void displayjsx.showErrorMsg(
                  `Error in ${Description}: After deleting ${deleteSerialNumCount} serial numbers, remaining count (${remainCount}) must match quantity (${quantityCount}).`
                );
                return false;
              }
            }

            // Case 4: Quantity matches the serial number count (Valid Case)
            if (quantityCount === serialNumCount) {
              const chkSerialNum = x.SerialNumMasterAdds;
              if (chkSerialNum) {
                for (const obj of chkSerialNum) {
                  if (!obj.SerialNumText || obj.SerialNumText.trim() === "") {
                    void displayjsx.showErrorMsg(
                      `Error in ${Description}: Serial numbers cannot be empty or null.`
                    );
                    return false;
                  }
                  // Check for duplicate serial numbers across all records
                  if (allSerialNumbers.has(obj.SerialNumText.trim())) {
                    void displayjsx.showErrorMsg(
                      `Error in ${Description}: Serial number "${obj.SerialNumText}" is duplicated.`
                    );
                    return false;
                  }
                  allSerialNumbers.add(obj.SerialNumText.trim()); // Store unique serial numbers
                }
              }
              continue; // No error, proceed to the next record
            }
          }
        }

        console.log("Form Submitted with Values:", {
          newScrapDetailsRecords,
          existingScrapDetailsRecords,
        });

        const data = {
          ScrapId: id ? parseInt(id, 10) : 0,
          ScrapTicketNo: values.ScrapTicketNo,
          RequestBy: values.RequestBy,
          DivisionId: values.DivisionId,
          DepartmentId: values.DepartmentId,
          MovementTypeId: values.MovementTypeId,
          CategoryId: values.CategoryId,
          SubCategoryId: values.SubCategoryId,
          PlantCodeId: values.PlantCodeId,
          PlantNameId: values.PlantNameId,
          ProductionLineId: values.ProductionLineId,
          MaterialTypeId: values.MaterialTypeId,
          GlCode: values.GlCode,
          CostCenter: values.CostCenter,
          Comments: values.Comments,
          IsReUseMaterial: values.IsReUseMaterial,
          IsReadAttachedDoc: values.IsReadAttachedDoc,
          UserId: user?.employeeId,
          ScrapMasterAttachmentAdds: fileList ? mapFiles(fileList) : [],
          ScrapMasterDetailsAdds: allScrapDetailsRecords ?? [],
          ReUseScrapMasterDetailsAdds: allReUseScrapDetailsRecords ?? [],
          SerialNumMasterDeletes:
            deletedSerialNumList.filter((x) => !x.IsNew) ?? [],
          DeletedScrapDetailsAttachmentIds: deletedSerialFileList ?? [],
          IsSubmit: submitFormState.IsSubmit,
          IsAmendReSubmitTask: submitFormState.IsAmendReSubmitTask,
          SeqNumber: submitFormState.SeqNumber,
          SelectedUserId: submitFormState.SelectedUserId,
          IsNa: submitFormState.IsNa,
        };
        //debugger;
        setLoading(true);
        useScrapMasterAddOrUpdateMutation
          .mutateAsync(data)
          .then(async (response) => {
            setLoading(false);

            const getResObj = response.Data;

            if (getResObj.ValidationMsg != null) {
              void displayjsx.showErrorMsg(getResObj.ValidationMsg);
              return false;
            }

            const ScrapId = getResObj.ScrapId;
            //console.log(getResObj);
            setLoading(true);
            if (isEditMode != true) {
              if (fileList && Array.isArray(fileList)) {
                const spHttpClient =
                  webPartContext?.spHttpClient as unknown as SPHttpClient;

                void (await renameFolder(
                  DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
                  WEB_URL,
                  spHttpClient,
                  intialFolderName,
                  DOCUMENT_LIBRARIES.Scrap_Doc_Dir_PreFix + ScrapId
                ));
              }
            }

            if (isSaveClick == true) {
              void displayjsx.showSuccess(
                "Scrap Ticket form saved successfully."
              );
            } else if (isSaveClick == false) {
              void displayjsx.showSuccess(
                "Scrap Ticket form submitted successfully."
              );
            } else {
              void displayjsx.showSuccess(
                "Scrap Ticket form saved successfully."
              );
            }

            if (isFromAllRequest) {
              navigate("/", {
                state: {
                  currentTabState: "isFromAllRequest",
                },
              });
            } else if (isApproverRequest) {
              navigate("/", {
                state: {
                  currentTabState: "isApproverRequest",
                },
              });
            } else {
              navigate("/");
            }
          })
          .catch((error) => {
            setLoading(false);
            void displayjsx.showErrorMsg("Error submitting form.");
          });
      })
      .catch((error) => {
        setLoading(false);
      });
  };

  //#endregion

  //#region MasterAttchment Handles

  const mapScrapMasterAttachments = (
    attachments: ScrapMasterAttachmentModel[]
  ): AppUploadFileModel[] => {
    return attachments.map((fileObj) => {
      return {
        uid: fileObj.ScrapAttachmentId.toString() ?? "", // Unique ID of the file
        name: fileObj.DocumentName, // File name
        status: "done", // Status of the upload (done, uploading, etc.)
        url: null, // You can set this if you have a URL for the file
      } as AppUploadFileModel;
    });
  };

  const useAddScrapMasterAttachmentMutation = useAddScrapMasterAttachment();

  // Handle file upload
  const handleUpload = async (file: any) => {
    const MAX_FILES = 5;
    const MAX_FILE_SIZE_MB = 10;
    const ALLOWED_FILE_TYPES = [
      "application/msword",
      "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
      "application/vnd.ms-excel",
      "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
      "application/pdf",
      "application/vnd.ms-powerpoint",
      "application/vnd.openxmlformats-officedocument.presentationml.presentation",
      "image/jpeg", // Added for JPG and JPEG
      "image/png", // Added for PNG
    ];

    // Check if the file with the same name already exists in the fileList
    const isDuplicate = fileList.some(
      (existingFile: any) => existingFile.name === file.name
    );

    if (isDuplicate) {
      // Display a message indicating that the file already exists
      void displayjsx.showErrorMsg(
        `File with the name "${file.name}" already exists.`
      );
      return false; // Prevent the file from being added to the list
    }

    // Validate the maximum file count
    if (fileList.length >= MAX_FILES) {
      void displayjsx.showErrorMsg(
        `Cannot upload more than ${MAX_FILES} files.`
      );
      return false;
    }

    // Validate file size (convert size from bytes to MB)
    const fileSizeInMB = file.size / (1024 * 1024);
    if (fileSizeInMB > MAX_FILE_SIZE_MB) {
      void displayjsx.showErrorMsg(
        `File "${file.name}" exceeds the size limit of ${MAX_FILE_SIZE_MB} MB.`
      );
      return false;
    }

    // Validate file type using `some` instead of `includes`
    const isAllowedFileType = ALLOWED_FILE_TYPES.some(
      (type) => type === file.type
    );

    if (!isAllowedFileType) {
      void displayjsx.showErrorMsg(
        `File type not supported. Allowed types are: Word, Excel, PDF, PPT, JPG, PNG, JPEG.`
      );
      return false;
    }

    if (isEditMode) {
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
            DOCUMENT_LIBRARIES.Scrap_MasterAttchment
          );

          console.log(isValidFolder);
          // Upload the file
          await uploadFile(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            uploadFileItem,
            uploadFileItem.name,
            DOCUMENT_LIBRARIES.Scrap_MasterAttchment
          );

          // Add a record in the technical attachments
          await useAddScrapMasterAttachmentMutation.mutateAsync({
            UserId: user?.employeeId.toString() ?? "",
            data: {
              ScrapId: id?.toString() ?? "",
              DocumentName: uploadFileItem.name,
            },
          });

          // Refresh the technical instruction to get the updated file list
          const data = await getScrapMasterById(id!);
          const returnValue = data.Data;
          setFileList(
            mapScrapMasterAttachments(returnValue.ScrapMasterAttachmentView)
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
        }
      }
    } else {
      if (intialFolderName == "") {
        setIntialFolderName(
          `${user?.employeeId}_${Date.now().toString().slice(-6)}`
        );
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
            DOCUMENT_LIBRARIES.Scrap_MasterAttchment
          );

          console.log(isValidFolder);
          // Upload the file
          await uploadFile(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            uploadFileItem,
            uploadFileItem.name,
            DOCUMENT_LIBRARIES.Scrap_MasterAttchment
          );
          // If no duplicate, add the file to the fileList directly
          setFileList([...fileList, file]);
        } catch (error) {
          setLoading(false);
          void displayjsx.showErrorMsg(
            `Failed to saved ${uploadFileItem.name}.`
          );
        } finally {
          setLoading(false);
        }
      }
    }

    // Return false to prevent the default upload behavior
    return false;
  };

  const useDeleteScrapMasterAttchmentMutation = useDeleteScrapMasterAttchment();

  // Handle file removal
  const handleRemove = async (file: any) => {
    const confirm = await DeleteFileModal(file.name);
    if (confirm) {
      if (isEditMode && file.status == "done") {
        setLoading(true);
        useDeleteScrapMasterAttchmentMutation
          .mutateAsync(file.uid)
          .then(() => {
            setLoading(false);
            const newFileList = fileList.filter((f: any) => f.uid !== file.uid);
            void displayjsx.showSuccess(`${file.name} removed successfully.`);
            //message.success(`${file.name} removed successfully.`);
            setFileList(newFileList);
          })
          .catch((error) => {
            setLoading(false);
            void displayjsx.showErrorMsg(`Failed to remove ${file.name}.`);
            //message.error(`Failed to remove ${file.name}.`);
          });
      } else {
        const newFileList = fileList.filter((f: any) => f.uid !== file.uid);
        void displayjsx.showSuccess(`${file.name} removed successfully.`);
        //message.success(`${file.name} removed successfully.`);
        setFileList(newFileList);
      }
    }
  };

  //#endregion

  //#region  Load Data In Edit

  const loadData = (): void => {
    if (isEditMode || isViewMode) {
      setLoading(true);
      mutationOfUseGetScrapMasterById
        .mutateAsync(id!)
        .then((data) => {
          setLoading(false);
          const returnValue = data.Data;
          setExistingScrapMaster(returnValue);
          if (returnValue.IsSubmit) {
            setsubmitted(true);
          }
          form.setFieldsValue({
            RequestBy: returnValue.RequestBy,
            DivisionId: returnValue.DivisionId,
            DepartmentId: returnValue.DepartmentId,
            DivisionName: returnValue.DivisionName,
            DepartmentName: returnValue.DepartmentName,
            ScrapTicketNo: returnValue.ScrapTicketNo,
            MovementTypeId: returnValue.MovementTypeId,
            CategoryId: returnValue.CategoryId,
            SubCategoryId: returnValue.SubCategoryId,
            PlantCodeId: returnValue.PlantCodeId,
            PlantNameId: returnValue.PlantNameId,
            ProductionLineId: returnValue.ProductionLineId,
            MaterialTypeId: returnValue.MaterialTypeId,
            GlCode: returnValue.GlCode,
            CostCenter: returnValue.CostCenter,
            Comments: returnValue.Comments,
            IsReUseMaterial: returnValue.IsReUseMaterial,
            IsReadAttachedDoc: returnValue.IsReadAttachedDoc,
            ScrapMasterAttachmentAdds: returnValue.ScrapMasterAttachmentView
              ? setFileList(
                  mapScrapMasterAttachments(
                    returnValue.ScrapMasterAttachmentView
                  )
                )
              : null,
            DocNumOne: returnValue.DocNumOne,
            DocNumTwo: returnValue.DocNumTwo,
          });

          setDocValues({
            DocNumOne: returnValue.DocNumOne,
            DocNumTwo: returnValue.DocNumTwo,
          });

          if (returnValue.CategoryId > 0) {
            setCategortyEvent(returnValue.CategoryId);
          }

          const bindScrapMasterDetailsView = returnValue.ScrapMasterDetailsView;
          if (
            bindScrapMasterDetailsView &&
            Array.isArray(bindScrapMasterDetailsView)
          ) {
            setScrapDetails(bindScrapMasterDetailsView);

            // Map and flatten Serial Number Master View
            const bindSerialList = bindScrapMasterDetailsView.flatMap((x) => {
              return x.SerialNumMasterView.map((serialNum: any) => ({
                SerialNumId: serialNum.SerialNumId,
                ScrapDetailsId: serialNum.ScrapDetailsId,
                SerialNumText: serialNum.SerialNumText,
                IsNew: false,
              }));
            });

            // Update Serial Number List
            if (bindSerialList && Array.isArray(bindSerialList)) {
              setSerialNumList(bindSerialList);
            }
          }

          const bindReUseScrapMasterDetailsView =
            returnValue.ReUseScrapMasterDetailsView;
          if (
            bindReUseScrapMasterDetailsView &&
            Array.isArray(bindReUseScrapMasterDetailsView)
          ) {
            setReUseScrapDetail(bindReUseScrapMasterDetailsView);
          }

          if (
            returnValue?.Status == REQUEST_STATUS.UnderAmendment &&
            returnValue.UserId == user?.employeeId
          ) {
            setunderAmmendment(true);
          }
        })
        .catch((error) => {
          setLoading(false);
        });

      setLoading(true);
      useGetCurrentApproverTaskMutation
        .mutateAsync(id!)
        .then((data) => {
          setLoading(false);
          const returnValue = data.Data;
          setcurrentApproverTask(returnValue);
        })
        .catch((error) => {
          setLoading(false);
        });
    }
  };

  React.useEffect(() => {
    loadData();
  }, [isEditMode, isViewMode]);

  React.useEffect(() => {
    debugger;
    useGetScrapWorkFlowMutation
      .mutateAsync(id ?? "0")
      .then((data) => {
        setapproveerFlowData(data.Data);
      })
      .catch((err) => {
        setapproveerFlowData([]);
      });
  }, []);

  //#endregion

  //#region WorkFlow Buttons
  const handleApprove = async (comment: string): Promise<void> => {
    const data = {
      workflowId: currentApproverTask?.workflowId.toString() ?? "0",
      type: "1", //Approved
      comment: comment,
      scrapId: existingScrapMaster.ScrapId,
    };
    setLoading(true);
    useUpdateApproveAskToAmendMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);

        void displayjsx.showSuccess("Scrap Ticket has been approved.");
        if (isFromAllRequest) {
          navigate("/", {
            state: {
              currentTabState: "isFromAllRequest",
            },
          });
        } else if (isApproverRequest) {
          navigate("/", {
            state: {
              currentTabState: "isApproverRequest",
            },
          });
        } else {
          navigate("/");
        }
      })
      .catch((c) => {
        setLoading(false);
      });

    // Simulate API call
    //await new Promise((resolve) => setTimeout(resolve, 1000));
  };

  const handleAskToAmend = async (comment: string): Promise<void> => {
    const data = {
      workflowId: currentApproverTask?.workflowId.toString() ?? "0",
      type: "3", //AskToAmend
      comment: comment,
      scrapId: existingScrapMaster.ScrapId,
    };
    setLoading(true);
    useUpdateApproveAskToAmendMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);
        //navigate("/");
        void displayjsx.showSuccess(
          "Scrap Ticket has been requested to amend."
        );
        if (isFromAllRequest) {
          navigate("/", {
            state: {
              currentTabState: "isFromAllRequest",
            },
          });
        } else if (isApproverRequest) {
          navigate("/", {
            state: {
              currentTabState: "isApproverRequest",
            },
          });
        } else {
          navigate("/");
        }
      })
      .catch((c) => {
        setLoading(false);
      });
  };

  const handlePullBack = async (comment: string): Promise<void> => {
    const data = {
      scrapId: existingScrapMaster.ScrapId,
      comments: comment,
    };
    setLoading(true);
    usePullBackMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);
        void displayjsx.showSuccess("Scrap Ticket has been pulled back.");
        if (isFromAllRequest) {
          navigate("/", {
            state: {
              currentTabState: "isFromAllRequest",
            },
          });
        } else if (isApproverRequest) {
          navigate("/", {
            state: {
              currentTabState: "isApproverRequest",
            },
          });
        } else {
          navigate("/");
        }
      })
      .catch((c) => {
        setLoading(false);
      });
  };

  const handleDelegate = async (
    userId: string,
    comment: string
  ): Promise<void> => {
    const data = {
      FormId: existingScrapMaster.ScrapId,
      ActiveUserId: existingScrapMaster?.ActiveUserId,
      DelegateUserId: userId,
      Comments: comment,
    };
    setLoading(true);
    useActionInsertDelegateMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);
        void displayjsx.showSuccess("Scrap Ticket has been delegate.");
        if (isFromAllRequest) {
          navigate("/", {
            state: {
              currentTabState: "isFromAllRequest",
            },
          });
        } else if (isApproverRequest) {
          navigate("/", {
            state: {
              currentTabState: "isApproverRequest",
            },
          });
        } else {
          navigate("/");
        }
      })
      .catch((c) => {
        setLoading(false);
      });
  };

  const handleIGAction = async (action: string): Promise<void> => {
    if (action === "save") {
      try {
        await form.validateFields(["DocNumOne"]); // Validate only DocNumOne field
        await form.validateFields(["DocNumTwo"]);

        const docNumOneValue = form.getFieldValue("DocNumOne") ?? null;
        const docNumTwoValue = form.getFieldValue("DocNumTwo") ?? null;

        const data = {
          WorkflowId: currentApproverTask?.workflowId.toString() ?? "0",
          ScrapId: existingScrapMaster.ScrapId,
          DocNumOne: docNumOneValue,
          DocNumTwo: docNumTwoValue,
          Action: "save",
        };
        setLoading(true);
        useActionIgSaveOrSubmitMutation
          .mutateAsync(data)
          .then((res) => {
            setLoading(false);
            void displayjsx.showSuccess(
              "Scrap Ticket has been requested to save."
            );

            if (isFromAllRequest) {
              navigate("/", {
                state: {
                  currentTabState: "isFromAllRequest",
                },
              });
            } else if (isApproverRequest) {
              navigate("/", {
                state: {
                  currentTabState: "isApproverRequest",
                },
              });
            } else {
              navigate("/");
            }
          })
          .catch((err) => {
            setLoading(false);
          });
      } catch (error) {}
    } else if (action === "submit") {
      try {
        await form.validateFields(["DocNumOne"]); // Validate only DocNumOne field
        await form.validateFields(["DocNumTwo"]);

        const docNumOneValue = form.getFieldValue("DocNumOne") ?? null;
        const docNumTwoValue = form.getFieldValue("DocNumTwo") ?? null;

        const data = {
          WorkflowId: currentApproverTask?.workflowId.toString() ?? "0",
          ScrapId: existingScrapMaster.ScrapId,
          DocNumOne: docNumOneValue,
          DocNumTwo: docNumTwoValue,
          Action: "submit",
        };
        setLoading(true);
        useActionIgSaveOrSubmitMutation
          .mutateAsync(data)
          .then((res) => {
            setLoading(false);
            void displayjsx.showSuccess(
              "Scrap Ticket has been requested to submit."
            );

            if (isFromAllRequest) {
              navigate("/", {
                state: {
                  currentTabState: "isFromAllRequest",
                },
              });
            } else if (isApproverRequest) {
              navigate("/", {
                state: {
                  currentTabState: "isApproverRequest",
                },
              });
            } else {
              navigate("/");
            }
          })
          .catch((err) => {
            setLoading(false);
          });
      } catch (error) {
        setLoading(false);
      }
    }
  };
  //#endregion

  const [activeKey, setActiveKey] = useState<string>("1");

  const handleTabChange = (key: string) => {
    setActiveKey(key);
  };

  const operations = (
    <span>
      {!isViewMode && (
        <span>
          {!submitted && activeKey === "1" && (
            <Button
              type="primary"
              className="btn btn-primary mb-8"
              onClick={() => onSaveButton()}
              style={{ marginRight: "10px" }}
              disabled={isViewMode}
            >
              Save
            </Button>
          )}

          {!submitted && activeKey === "1" && (
            <Button
              type="primary"
              className="btn btn-primary mb-8"
              onClick={() => onSubmitButton()}
              disabled={isViewMode}
            >
              Submit
            </Button>
          )}

          {activeKey === "1" && underAmmendment && (
            <Button
              type="primary"
              className="btn btn-primary mb-8"
              onClick={() => onReSubmitButton()}
              disabled={isViewMode}
            >
              Resubmit
            </Button>
          )}
        </span>
      )}

      {true && (
        <WorkFlowButtons
          onApprove={handleApprove}
          onAskToAmend={handleAskToAmend}
          onPullBack={handlePullBack}
          onDelegate={handleDelegate}
          onIGAction={handleIGAction}
          currentApproverTask={currentApproverTask}
          existingScrapMaster={existingScrapMaster}
          isFormModified={isEditMode ? true : false}
          isFromAllRequest={isFromAllRequest}
        />
      )}
    </span>
  );

  const items: TabsProps["items"] = [
    {
      key: "1",
      label: "Form",
      children: (
        <ScrapTicketForm
          form={form}
          id={id}
          onFinish={onFinish}
          isEditMode={isEditMode}
          isViewMode={isViewMode}
          intialFolderName={intialFolderName}
          categoryEvent={categoryEvent}
          scrapDetails={scrapDetails}
          setScrapDetails={setScrapDetails}
          reUseScrapDetail={reUseScrapDetail}
          setReUseScrapDetail={setReUseScrapDetail}
          fileList={fileList}
          handleUpload={handleUpload}
          handleRemove={handleRemove}
          serialNumList={serialNumList}
          setSerialNumList={setSerialNumList}
          deletedSerialNumList={deletedSerialNumList}
          setDeletedSerialNumList={setDeletedSerialNumList}
          deletedSerialFileList={deletedSerialFileList}
          setDeletedSerialFileList={setDeletedSerialFileList}
          currentApproverTask={currentApproverTask}
          existingScrapMaster={existingScrapMaster}
          isApproverRequest={isApproverRequest}
          docValues={docValues}
        />
      ),
    },
    {
      key: "2",
      label: "Histroy",
      children: <HistoryTab ScrapId={id?.toString() ?? "0"} />,
    },
    {
      key: "3",
      label: "Workflow",
      children: <Workflow approverTasks={approveerFlowData ?? []} />,
    },
  ];

  // Handle Plant Selection
  const handlePlantSelect = (plantId: number) => {
    setSelectedPlant(plantId);
    setSelectedEmployee(null); // Reset Employee selection when Plant changes
  };

  // Handle Employee Selection
  const handleEmployeeSelect = (empId: number) => {
    setSelectedEmployee(empId);
  };

  // Confirm Modal Selection
  const handleModalOk = () => {
    if (selectedPlant !== -1 && !selectedEmployee) {
      void displayjsx.showErrorMsg("Employee selection is required!");
      return;
    }

    setSubmitFormState({
      ...submitFormState,
      SelectedUserId: selectedEmployee,
      IsNa: selectedPlant === -1 ? true : false,
    });
    form.submit(); // Trigger form submit programmatically if "Yes" is clicked

    setIsModalVisible(false);
  };

  //#region Renders
  return (
    <PageLayout title={"Scrap Ticket"}>
      <div>
        <div className="p-4">
          <div
            style={{
              display: "flex",
              justifyContent: "space-between",
            }}
          >
            <Button
              icon={<LeftCircleFilled />}
              className="back-button"
              type="text"
              onClick={() => {
                if (isFromAllRequest) {
                  navigate("/", {
                    state: {
                      currentTabState: "isFromAllRequest",
                    },
                  });
                } else if (isApproverRequest) {
                  navigate("/", {
                    state: {
                      currentTabState: "isApproverRequest",
                    },
                  });
                } else {
                  navigate("/");
                }
              }}
              style={{
                color: "#1E293B",
                fontSize: "18px",
                textDecoration: "none solid rgb(30, 41, 59)",
              }}
            >
              Back
            </Button>
          </div>
          <Tabs
            tabBarExtraContent={operations}
            items={items}
            onChange={handleTabChange}
            //activeKey={getKeyFromTabState(activeKey)}
            activeKey={activeKey}
          />
        </div>
      </div>

      {/* Modal for Plant & Employee Selection */}
      <Modal
        title="Select Plant & Employee"
        open={isModalVisible}
        onCancel={() => setIsModalVisible(false)}
        footer={[
          <Button key="cancel" onClick={() => setIsModalVisible(false)}>
            Cancel
          </Button>,
          <Button key="submit" type="primary" onClick={handleModalOk}>
            Submit
          </Button>,
        ]}
      >
        {/* Plant Code Selection */}
        <div>
          <label>Plant Code</label>
          <Select
            style={{ width: "100%" }}
            placeholder="Select a Plant Code"
            value={selectedPlant}
            onChange={handlePlantSelect}
          >
            {plantCodes.map((plant) => (
              <Option key={plant.PlantCodeId} value={plant.PlantCodeId}>
                {plant.PlantCode}
              </Option>
            ))}
          </Select>
        </div>

        {/* Employee Selection - Disabled if "NA" is selected */}
        <div style={{ marginTop: "15px" }}>
          <label>Employee</label>
          <Select
            style={{ width: "100%" }}
            placeholder="Select an Employee"
            value={selectedEmployee}
            onChange={handleEmployeeSelect}
            disabled={selectedPlant === -1}
          >
            {employees
              .filter((emp) => emp.PlantCodeId === selectedPlant)
              .map((emp) => (
                <Option key={emp.UserId} value={emp.UserId}>
                  {emp.EmployeeName}
                </Option>
              ))}
          </Select>
        </div>
      </Modal>

      <Spin spinning={loading} fullscreen />
    </PageLayout>
  );

  //#endregion
};

export default ScrapTicketMain;
