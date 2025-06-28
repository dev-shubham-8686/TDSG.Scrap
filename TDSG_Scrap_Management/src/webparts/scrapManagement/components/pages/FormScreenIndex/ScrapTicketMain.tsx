import React, { useState } from "react";
import { Button, Form, Modal, Select, Spin, Tabs, TabsProps } from "antd";
import { useLocation, useNavigate, useParams } from "react-router-dom";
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
import { navigateBasedOnRequest } from "../../common/navigateBasedOnRequest";
import SaveAndSubmitModal from "../../common/saveModal";
import {
  validateReUseScrapDetails,
  validateScrapDetails,
  validateScrapSerialDetails,
  validateUploadFile,
} from "../../common/helper";
import { useActionScrapDataChangeTrigger } from "../../../api/command/actionScrapDataChangeTrigger";
import useScrapMasterSelection from "../../../api/query/useGetScrapMasterSelection";
import DeleteModal from "../../common/deleteModal";
import { useScrapMasterDelete } from "../../../api/command/scrapMasterDelete";

const { Option } = Select;

interface ScrapTicketMainProps {
  isViewMode: boolean;
}

const ScrapTicketMain: React.FC<ScrapTicketMainProps> = ({ isViewMode }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const webPartContext = React.useContext(WebPartContext);
  const user = React.useContext(UserContext);
  const { isApproverRequest, isFromAllRequest } = location.state || {};

  const { data: masters } = useScrapMasterSelection();

  const { id } = useParams<{ id: string }>(); // For update/view mode
  const isEditMode = Boolean(id); // Check if we're in edit mode

  const [form] = Form.useForm();
  const [loading, setLoading] = React.useState<boolean>(false);
  const [lineErrorModalVisible, setLineErrorModalVisible] = useState(false);
  const [lineErrorText, setLineErrorText] = useState("");
  const [showErrorLink, setShowErrorLink] = useState(false);
  const [isScrapDetailsValidated, setisScrapDetailsValidated] =
    React.useState<boolean>(false);
  const [isReuseScrapDetails532Done, setisReuseScrapDetails532Done] =
    React.useState<boolean>(false);

  const [approveerFlowData, setapproveerFlowData] = React.useState<any>([]);
  const [existingScrapMaster, setExistingScrapMaster] =
    React.useState<any>(null);
  const [currentApproverTask, setcurrentApproverTask] =
    React.useState<IGetCurrentApproverTask | null>(null);
  const [submitted, setsubmitted] = React.useState<boolean | null>(false);
  const [status, setstatus] = useState("");
  const [underAmmendment, setunderAmmendment] = React.useState<boolean>(false);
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
  const [IsSapReversal, setIsSapReversal] = useState<boolean | null>(null);
  const [IsAnyQtyAddOrUpdate, setIsAnyQtyAddOrUpdate] = useState<
    boolean | null
  >(null);

  const useGetScrapWorkFlowMutation = useGetScrapWorkFlow();
  const useGetCurrentApproverTaskMutation = useGetCurrentApproverTask();
  const usePullBackMutation = usePullBack();
  const useUpdateApproveAskToAmendMutation = useUpdateApproveAskToAmend();
  const useScrapMasterAddOrUpdateMutation = useScrapMasterAddOrUpdate();
  const mutationOfUseGetScrapMasterById = useGetScrapMasterById();
  const useActionIgSaveOrSubmitMutation = useActionIgSaveOrSubmit();
  const useGetQcMembersMutation = useGetQcMembers();
  const useActionInsertDelegateMutation = useActionInsertDelegate();
  const useDeleteScrapMasterAttchmentMutation = useDeleteScrapMasterAttchment();
  const useAddScrapMasterAttachmentMutation = useAddScrapMasterAttachment();
  const useActionScrapDataChangeTriggerMutation =
    useActionScrapDataChangeTrigger();
  const useScrapMasterDeleteMutation = useScrapMasterDelete();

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

  const handleOpenModal = async () => {
    // Get values from the form
    const { IsQcApproval, PlantNameId } = form.getFieldsValue([
      "IsQcApproval",
      "PlantNameId",
    ]);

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

        // Determine plant selection logic
        let finalSelectedPlant = PlantNameId; // Default to selected ID

        const selectedPlantData = res.Data.PlantCodes?.find(
          (plant) => plant.PlantCodeId === PlantNameId
        );

        const selectedPlantCode = selectedPlantData?.PlantCode || "";

        if (!IsQcApproval) {
          finalSelectedPlant = -1; // NA if IsQcApproval is OFF
        } else if (
          IsQcApproval &&
          selectedPlantCode !== "GJAA" &&
          selectedPlantCode !== "GJAM" &&
          selectedPlantCode !== "GJAZ"
        ) {
          finalSelectedPlant = -1; // NA if IsQcApproval is ON but plant is not allowed
        }

        setSelectedPlant(finalSelectedPlant);
      }
    } catch (err) {
      console.log(err);
    } finally {
      setLoading(false);
    }
  };

  const onSaveButton = () => {
    console.log(form.getFieldsValue());
    form
      .validateFields()
      .then(async () => {
        const confirm = await SaveAndSubmitModal(
          "Are you sure you want to save the form?"
        );
        if (confirm) {
          setIsSaveClick(true);
          setSubmitFormState({
            ...submitFormState,
            IsSubmit: false,
            IsAmendReSubmitTask: false,
          });
          form.submit(); // Trigger form submit programmatically if "Yes" is clicked
        }
      })
      .catch((err) => {
        return false;
      });
  };

  const onSubmitButton = () => {
    console.log(form.getFieldsValue());
    form
      .validateFields()
      .then(async () => {
        const confirm = await SaveAndSubmitModal(
          "Are you sure you want to submit the form?"
        );

        if (confirm) {
          setIsSaveClick(false);
          setSubmitFormState({
            ...submitFormState,
            IsSubmit: true,
            IsAmendReSubmitTask: false,
          });
          await handleOpenModal();
        }
      })
      .catch((err) => {
        return false;
      });
  };

  const onReSubmitButton = () => {
    form
      .validateFields()
      .then(async () => {
        const confirm = await SaveAndSubmitModal(
          "Are you sure you want to resubmit the form?"
        );

        if (confirm) {
          setIsAnyQtyAddOrUpdate(null);
          setIsSaveClick(false);
          setSubmitFormState({
            ...submitFormState,
            IsSubmit: true,
            IsAmendReSubmitTask: true,
          });

          const newScrapDetailsRecords = scrapDetails
            .filter((row) => row.IsNew)
            .map((row) => ({
              ScrapDetailsId: 0,
              ScrapId: 0,
              Quantity: row.Quantity,
            }));

          const existingScrapDetailsRecords = scrapDetails
            .filter((row) => !row.IsNew)
            .map((row) => ({
              ScrapDetailsId: row.ScrapDetailsId,
              ScrapId: row.ScrapId,
              Quantity: row.Quantity,
            }));

          const newReUseScrapDetailsRecords = reUseScrapDetail
            .filter((row) => row.IsNew)
            .map((row) => ({
              ReUseScrapDetailsId: 0,
              ScrapId: 0,
              Quantity: row.Quantity,
            }));

          const existingReUseScrapDetailsRecords = reUseScrapDetail
            .filter((row) => !row.IsNew)
            .map((row) => ({
              ReUseScrapDetailsId: row.ReUseScrapDetailsId,
              ScrapId: row.ScrapId,
              Quantity: row.Quantity,
            }));

          const allScrapDetailsRecords = [
            ...newScrapDetailsRecords,
            ...existingScrapDetailsRecords,
          ];

          const allReUseScrapDetailsRecords = [
            ...newReUseScrapDetailsRecords,
            ...existingReUseScrapDetailsRecords,
          ];

          const data = {
            ScrapId: id ? parseInt(id, 10) : 0,
            IsReUseMaterial: form.getFieldValue("IsReUseMaterial") ?? null,
            ScrapMasterDetailsDataChangeDtos: allScrapDetailsRecords ?? [],
            ReUseScrapMasterDetailsDataChangeDtos:
              allReUseScrapDetailsRecords ?? [],
          };

          try {
            setLoading(true);

            const mutationOfScrapDataChangeTriggerMutation =
              await useActionScrapDataChangeTriggerMutation.mutateAsync(data);

            if (mutationOfScrapDataChangeTriggerMutation.Data.Result === true) {
              setIsAnyQtyAddOrUpdate(true);
              await handleOpenModal();
            } else {
              setIsAnyQtyAddOrUpdate(false);
              form.submit();
            }
          } finally {
            setLoading(false);
          }
        }
      })
      .catch((err) => {
        return false;
      });
  };

  const handleDelete = async (id: string): Promise<void> => {
    const confirm = await DeleteModal(
      "Are you sure you want to Cancel this scrap ticket?"
    );
    if (confirm) {
      setLoading(true);
      useScrapMasterDeleteMutation
        .mutateAsync(id)
        .then(() => {
          setLoading(false);
          void displayjsx.showSuccess(
            "Scrap Ticket has been cancelled successfully!"
          );

          navigateBasedOnRequest(navigate, isFromAllRequest, isApproverRequest);
        })
        .catch((error) => {
          setLoading(false);
        });
    }
  };

  const onFinish = async (values: any) => {
    setLoading(true);
    await form
      .validateFields()
      .then(() => {
        const isReUseMaterialOn =
          form.getFieldValue("IsReUseMaterial") ?? false;

        if (!scrapDetails || scrapDetails.length === 0) {
          void displayjsx.showErrorMsg("Scrap Details are required.");
          return false;
        }

        if (isReUseMaterialOn) {
          if (!reUseScrapDetail || reUseScrapDetail.length === 0) {
            void displayjsx.showErrorMsg("ReuseScrap Details are required.");
            return false;
          }
        }

        if (!validateScrapDetails(scrapDetails, displayjsx.showErrorMsg)) {
          return false;
        }

        if (
          !validateReUseScrapDetails(reUseScrapDetail, displayjsx.showErrorMsg)
        ) {
          return false;
        }

        const newScrapDetailsRecords = scrapDetails
          .filter((row) => row.IsNew)
          .map((row) => ({
            ScrapDetailsId: 0,
            ScrapId: 0,
            MaterialId: row.MaterialId,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOM: row.UOM,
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
                  (x) =>
                    x.IsNew &&
                    x.ScrapDetailsId == row.ScrapDetailsId &&
                    x?.SerialNumText?.trim() !== "" &&
                    x?.SerialNumText !== null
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
            MaterialId: row.MaterialId,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOM: row.UOM,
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
                  (x) =>
                    x.ScrapDetailsId == row.ScrapDetailsId &&
                    x?.SerialNumText?.trim() !== "" &&
                    x?.SerialNumText !== null
                )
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
            MaterialId: row.MaterialId,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOM: row.UOM,
            SAPAreaId: row.SAPAreaId,
            GlCode: row.GlCode,
            Memo: row.Memo,
          }));

        const existingReUseScrapDetailsRecords = reUseScrapDetail
          .filter((row) => !row.IsNew)
          .map((row) => ({
            ReUseScrapDetailsId: row.ReUseScrapDetailsId,
            ScrapId: row.ScrapId,
            MaterialId: row.MaterialId,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOM: row.UOM,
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
          IsQcApproval: values.IsQcApproval,
          MovementTypeMaster_Other: values.MovementTypeMaster_Other,
          IsAnyQtyAddOrUpdate: IsAnyQtyAddOrUpdate,
          CivicCode: values.CivicCode,
          Category_Other: values.Category_Other,
          SubCategory_Other: values.SubCategory_Other,
        };

        //apply validattion
        const selectedMaterialType = masters?.MaterialTypeMasterSelView?.filter(
          (c) => !c.IsDeleted || c.MaterialTypeId === values.MaterialTypeId
        ).find((item) => item.MaterialTypeId === values.MaterialTypeId);

        const materialTypeName = selectedMaterialType?.MaterialTypeName ?? null;
        const isValidSerial = validateScrapSerialDetails(
          materialTypeName,
          allScrapDetailsRecords,
          deletedSerialNumList,
          displayjsx.showErrorMsg
        );
        if (!isValidSerial) {
          return false;
        }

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
            } else if (
              isSaveClick == false &&
              submitFormState.IsAmendReSubmitTask
            ) {
              void displayjsx.showSuccess(
                "Scrap Ticket form Resubmitted successfully."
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
            navigateBasedOnRequest(
              navigate,
              isFromAllRequest,
              isApproverRequest
            );
          })
          .catch((error) => {
            setLoading(false);
            void displayjsx.showErrorMsg("Error submitting form.");
          });
      })
      .catch((error) => {
        setLoading(false);
      })
      .finally(() => {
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

  // Handle file upload
  const handleUpload = async (file: any) => {
    if (!validateUploadFile(file, fileList, displayjsx)) {
      return false;
    }

    if (isEditMode) {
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
            DOCUMENT_LIBRARIES.Scrap_MasterAttchment
          );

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
          await checkAndCreateFolder(
            webPartContext,
            DOCUMENT_LIBRARIES.Scrap_Doc_Dir,
            folderName,
            DOCUMENT_LIBRARIES.Scrap_MasterAttchment
          );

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
    return false;
  };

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
            setFileList(newFileList);
          })
          .catch((error) => {
            setLoading(false);
            void displayjsx.showErrorMsg(`Failed to remove ${file.name}.`);
          });
      } else {
        const newFileList = fileList.filter((f: any) => f.uid !== file.uid);
        void displayjsx.showSuccess(`${file.name} removed successfully.`);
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
          setstatus(returnValue?.Status);
          if (returnValue.IsSubmit) {
            setsubmitted(true);
          }
          if (returnValue.Error) {
            setLineErrorText(returnValue.Error);
            setShowErrorLink(true);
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
            MovementTypeMaster_Other: returnValue.MovementTypeMaster_Other,
            IsQcApproval: returnValue.IsQcApproval,
            CivicCode: returnValue.CivicCode,
            Category_Other: returnValue.Category_Other,
            SubCategory_Other: returnValue.SubCategory_Other,
            ErrorMessage: returnValue.Error,
          });

          setDocValues({
            DocNumOne: returnValue.DocNumOne,
            DocNumTwo: returnValue.DocNumTwo,
          });

          if (returnValue.CategoryId) {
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

          setIsSapReversal(returnValue.IsSapReversal === false ? false : true);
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
    let valid = false;
    if (scrapDetails.length > 0) {
      valid = scrapDetails.every((detail) => detail.IsSerialValidated);
    } else {
      valid = true;
    }
    setisScrapDetailsValidated(valid);
  }, [scrapDetails]);

  React.useEffect(() => {
    let valid = true;
    if (reUseScrapDetail.length > 0) {
      valid = reUseScrapDetail.every((detail) => detail.Is532Done);
    } else {
      valid = true;
    }
    setisReuseScrapDetails532Done(valid);
  }, [reUseScrapDetail]);

  React.useEffect(() => {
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
    const ApproveNum = "1";

    const data = {
      workflowId: currentApproverTask?.workflowId.toString() ?? "0",
      type: ApproveNum, //Approved
      comment: comment,
      scrapId: existingScrapMaster.ScrapId,
    };
    setLoading(true);
    useUpdateApproveAskToAmendMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);
        void displayjsx.showSuccess("Scrap Ticket has been approved.");
        navigateBasedOnRequest(navigate, isFromAllRequest, isApproverRequest);
      })
      .catch((c) => {
        setLoading(false);
      });
  };

  const handleAskToAmend = async (
    comment: string,
    IsSapReversal: boolean
  ): Promise<void> => {
    const AskToAmendNum = "3";
    const data = {
      workflowId: currentApproverTask?.workflowId.toString() ?? "0",
      type: AskToAmendNum, //AskToAmend
      comment: comment,
      scrapId: existingScrapMaster.ScrapId,
      isSapReversal: IsSapReversal ? "true" : "false",
    };
    setLoading(true);
    useUpdateApproveAskToAmendMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);
        void displayjsx.showSuccess(
          "Scrap ticket has been successfully sent for Amendment."
        );
        navigateBasedOnRequest(navigate, isFromAllRequest, isApproverRequest);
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
        void displayjsx.showSuccess(
          "Scrap Ticket has been successfully Pulled Back."
        );
        navigateBasedOnRequest(navigate, isFromAllRequest, isApproverRequest);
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
        navigateBasedOnRequest(navigate, isFromAllRequest, isApproverRequest);
      })
      .catch((c) => {
        setLoading(false);
      });
  };

  const handleIGAction = async (action: string): Promise<void> => {
    if (action === "save") {
      try {
        await form.validateFields([
          "DocNumOne",
          "DocNumTwo",
          "MovementTypeId",
          "MovementTypeMaster_Other",
        ]); // Validate only DocNumOne field

        const docNumOneValue = form.getFieldValue("DocNumOne") ?? null;
        const docNumTwoValue = form.getFieldValue("DocNumTwo") ?? null;
        const movementTypeId = form.getFieldValue("MovementTypeId") ?? null;
        const movementTypeMasterOther =
          form.getFieldValue("MovementTypeMaster_Other") ?? null;

        const data = {
          WorkflowId: currentApproverTask?.workflowId.toString() ?? "0",
          ScrapId: existingScrapMaster.ScrapId,
          DocNumOne: docNumOneValue,
          DocNumTwo: docNumTwoValue,
          MovementTypeId: movementTypeId,
          MovementTypeMaster_Other: movementTypeMasterOther,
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
            navigateBasedOnRequest(
              navigate,
              isFromAllRequest,
              isApproverRequest
            );
          })
          .catch((err) => {
            setLoading(false);
          });
      } catch (error) {}
    } else if (action === "submit") {
      try {
        await form.validateFields([
          "DocNumOne",
          "DocNumTwo",
          "MovementTypeId",
          "MovementTypeMaster_Other",
        ]); // Validate only DocNumOne field

        const docNumOneValue = form.getFieldValue("DocNumOne") ?? null;
        const docNumTwoValue = form.getFieldValue("DocNumTwo") ?? null;
        const movementTypeId = form.getFieldValue("MovementTypeId") ?? null;
        const movementTypeMasterOther =
          form.getFieldValue("MovementTypeMaster_Other") ?? null;

        const data = {
          WorkflowId: currentApproverTask?.workflowId.toString() ?? "0",
          ScrapId: existingScrapMaster.ScrapId,
          DocNumOne: docNumOneValue,
          DocNumTwo: docNumTwoValue,
          MovementTypeId: movementTypeId,
          MovementTypeMaster_Other: movementTypeMasterOther,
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

            navigateBasedOnRequest(
              navigate,
              isFromAllRequest,
              isApproverRequest
            );
          })
          .catch((err) => {
            setLoading(false);
          });
      } catch (error) {
        setLoading(false);
      }
    }
  };

  const handleReject = async (comment: string): Promise<void> => {
    const RejectedNum = "2";

    const data = {
      workflowId: currentApproverTask?.workflowId.toString() ?? "0",
      type: RejectedNum, //Rejected
      comment: comment,
      scrapId: existingScrapMaster.ScrapId,
    };
    setLoading(true);
    useUpdateApproveAskToAmendMutation
      .mutateAsync(data)
      .then((c) => {
        setLoading(false);
        void displayjsx.showSuccess("Scrap Ticket has been rejected.");
        navigateBasedOnRequest(navigate, isFromAllRequest, isApproverRequest);
      })
      .catch((c) => {
        setLoading(false);
      });
  };
  //#endregion

  const [activeKey, setActiveKey] = useState<string>("1");

  const handleTabChange = (key: string) => {
    setActiveKey(key);
  };

  const IsReadAttachedDoc = form.getFieldValue("IsReadAttachedDoc");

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

          {/* {!submitted && activeKey === "1" && (
            <Button
              type="primary"
              className="btn btn-primary mb-8"
              onClick={() => onSubmitButton()}
              disabled={isViewMode}
            >
              Submit
            </Button>
          )} */}

          {activeKey === "1" &&
            existingScrapMaster &&
            !underAmmendment &&
            isScrapDetailsValidated && (
              <Button
                type="primary"
                className="btn btn-primary mb-8"
                onClick={() => onSubmitButton()}
                disabled={isViewMode}
              >
                Submit
              </Button>
            )}

          {activeKey === "1" && underAmmendment && isScrapDetailsValidated && (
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

      {(isViewMode || isEditMode) && user?.isFromIGTeam && (
        <span>
          {activeKey === "1" &&
            status == REQUEST_STATUS.Completed &&
            isReuseScrapDetails532Done &&
            existingScrapMaster.RingiId === 0 && (
              <Button
                title="primary"
                className="btn btn-primary mb-8"
                onClick={() => handleDelete(existingScrapMaster.ScrapId)}
              >
                Cancel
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
          onReject={handleReject}
          currentApproverTask={currentApproverTask}
          existingScrapMaster={existingScrapMaster}
          isFormModified={isEditMode ? true : false}
          isFromAllRequest={isFromAllRequest}
          IsReadAttachedDoc={IsReadAttachedDoc ?? false}
        />
      )}
    </span>
  );

  const items: TabsProps["items"] = [
    {
      key: "1",
      label: "Form",
      children: (
        <>
          {showErrorLink && (
            <div style={{ marginBottom: 12 }}>
              <a
                href="#"
                onClick={(e) => {
                  e.preventDefault();
                  setLineErrorModalVisible(true);
                }}
                style={{
                  color: "red",
                  fontWeight: 500,
                  textDecoration: "underline",
                }}
              >
                View Form Errors
              </a>
            </div>
          )}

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
            IsSapReversal={IsSapReversal}
            underAmmendment={underAmmendment}
          />

          <Modal
            title="Form Errors"
            open={lineErrorModalVisible}
            onCancel={() => setLineErrorModalVisible(false)}
            footer={null}
          >
            <div style={{ color: "red", whiteSpace: "pre-wrap" }}>
              {lineErrorText}
            </div>
          </Modal>
        </>
      ),
    },
    {
      key: "2",
      label: "History",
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
      void displayjsx.showErrorMsg("Please Select QC Member!");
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
            <div>
              <Button
                icon={<LeftCircleFilled />}
                className="back-button"
                type="text"
                onClick={() =>
                  navigateBasedOnRequest(
                    navigate,
                    isFromAllRequest,
                    isApproverRequest
                  )
                }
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

              {/* Scrap Ticket Info */}
              {activeKey === "3" && existingScrapMaster && (
                <div
                  style={{
                    display: "flex",
                    justifyContent: "space-between",
                    flexDirection: "column",
                    gap: "4px",
                    marginTop: "2px",
                  }}
                >
                  <span>
                    <strong>Scrap Ticket No: </strong>
                    {existingScrapMaster.ScrapTicketNo}
                  </span>
                  <span>
                    <strong>Status: </strong>
                    {existingScrapMaster.Status}
                  </span>
                </div>
              )}
            </div>
          </div>
          <Tabs
            tabBarExtraContent={operations}
            items={items}
            onChange={handleTabChange}
            activeKey={activeKey}
          />
        </div>
      </div>

      {/* Modal for Plant & Employee Selection */}
      <Modal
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
        maskClosable={false}
      >
        {/* Plant Code Selection */}
        <div>
          <label>Approval Selection</label>
          <Select
            style={{ width: "100%" }}
            placeholder="Select a Plant Code"
            value={selectedPlant}
            onChange={handlePlantSelect}
            disabled={true}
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
          <label>QC Member</label>
          <Select
            style={{ width: "100%" }}
            placeholder="Select QC Member"
            value={selectedEmployee}
            onChange={handleEmployeeSelect}
            disabled={selectedPlant === -1}
            showSearch
            optionFilterProp="children"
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
