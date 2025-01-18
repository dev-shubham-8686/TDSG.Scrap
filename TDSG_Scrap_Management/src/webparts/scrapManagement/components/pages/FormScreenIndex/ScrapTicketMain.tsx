import React, { useState } from "react";
import { Button, Form, Modal, Spin, Tabs, TabsProps } from "antd";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faCircleExclamation,
  faPaperPlane,
  faSave,
} from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";
import { LeftCircleFilled } from "@ant-design/icons";
import ScrapTicketForm from "./ScrapTicketForm";
import { UserContext } from "../../../context/userContext";
import { scrapMasterAddOrUpdate } from "../../../api/command/scrapMasterAddOrUpdate";
import displayjsx from "../../../utils/displayjsx";
import { getScrapMasterById } from "../../../api/query/getScrapMasterById";
import { WebPartContext } from "../../../context/webpartContext";
import { renameFolder } from "../../../api/utility/utility";
import { DOCUMENT_LIBRARIES, WEB_URL } from "../../../GLOBAL_CONSTANT";
import { SPHttpClient } from "@microsoft/sp-http";
import { checkAndCreateFolder, uploadFile } from "../../../api/fileUploadApi";
import { addScrapMasterAttchment } from "../../../api/command/addScrapMasterAttchment";
import DeleteFileModal from "../../common/deleteFileModal";
import { deleteScrapMasterAttchment } from "../../../api/command/deleteScrapMasterAttchment";

const TAB_KEYS = {
  FORM: "1",
  HISTORY: "2",
  WORKFLOW: "3",
};

const TAB_NAME = {
  FORM: "formTab",
  HISTORY: "historyTab",
  WORKFLOW: "workflowTab",
};

interface ScrapTicketMainProps {
  isViewMode: boolean;
}

export interface ScrapMasterDetailsModel {
  ScrapDetailsId: number;
  ScrapId?: number;
  Description?: string;
  MaterialCode?: string;
  Quantity?: string;
  UOMId?: number;
  SAPAreaId?: number;
  GlCode?: string;
  Memo?: string;
  IsNew?: boolean;
}

const ScrapTicketMain: React.FC<ScrapTicketMainProps> = ({ isViewMode }) => {
  const navigate = useNavigate();
  const location = useLocation();
  const { isFromMyRequest, isApproverRequest, isFromAllRequest } =
    location.state || {};
  console.log(
    "FromTabState:::",
    isFromMyRequest,
    isApproverRequest,
    isFromAllRequest
  );
  const currentTabState = "1";
  const user = React.useContext(UserContext);
  const { id } = useParams<{ id: string }>(); // For update/view mode
  const isEditMode = Boolean(id); // Check if we're in edit mode
  const [isSaveClick, setIsSaveClick] = React.useState(false);
  const [form] = Form.useForm();
  const [loading, setLoading] = React.useState(false);
  const [fileList, setFileList] = React.useState<any>([]);
  const [intialFolderName, setIntialFolderName] = React.useState<string>(
    `${user?.employeeId}_${Date.now().toString().slice(-6)}`
  );
  const [categoryEvent, setCategortyEvent] = React.useState(null);

  const webPartContext = React.useContext(WebPartContext);

  const mapFiles = (fileList: any) => {
    if (isEditMode) {
      // In edit mode, filter files where status is not 'done' (i.e., new files)
      return fileList
        .filter((fileObj: any) => fileObj.status == null) // Only new files are processed
        .map((fileObj: any) => ({
          DocumentName: fileObj.name,
          DocumentFilePath: fileObj.name, // You can adjust this if the actual file path differs
        }));
    } else {
      // In non-edit mode, map all files (create mode)
      return fileList.map((fileObj: any) => ({
        DocumentName: fileObj.name,
        DocumentFilePath: fileObj.name, // Map existing/new files for create mode
      }));
    }
  };

  const initialScrapDetails: ScrapMasterDetailsModel[] = [
    // {
    //   Id: 1,
    //   Description: "test",
    //   Category: [{ Id: 1, title: "First" }],
    //   SerialNumbers: Array(4).fill({ Name: "12" }), // Ensure 5 blank fields
    // },
  ];
  // const initialScrapDetailsv2: any = [];
  const [scrapDetails, setScrapDetails] =
    useState<ScrapMasterDetailsModel[]>(initialScrapDetails);
  // const [scrapDetailv2, setScrapDetailsv2] = useState(initialScrapDetailsv2);

  const onSaveButton = () => {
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
        form.submit(); // Trigger form submit programmatically if "Yes" is clicked
      },
    });

    // setIsSaveClick(true);
    // form.submit();

    // const newRecords = scrapDetails.filter((row: ScrapMasterDetailsModel) => row.IsNew).map((row: ScrapMasterDetailsModel) => ({
    //   ScrapDetailsId: 0,
    //   ScrapId: 0,
    //   Description: row.Description,
    //   MaterialCode: row.MaterialCode,
    //   Quantity: row.Quantity,
    //   UOMId: row.UOMId,
    //   SAPAreaId: row.SAPAreaId,
    //   GlCode: row.GlCode,
    //   Memo: row.Memo
    // }));

    // const existingRecords = scrapDetails.filter((row: ScrapMasterDetailsModel) => !row.IsNew).map((row: ScrapMasterDetailsModel) => ({
    //   ScrapDetailsId: row.ScrapDetailsId,
    //   ScrapId: row.ScrapId,
    //   Description: row.Description,
    //   MaterialCode: row.MaterialCode,
    //   Quantity: row.Quantity,
    //   UOMId: row.UOMId,
    //   SAPAreaId: row.SAPAreaId,
    //   GlCode: row.GlCode,
    //   Memo: row.Memo
    // }));

    // console.log("Form Submitted with Values:", {
    //   newRecords,
    //   existingRecords,
    // });
  };

  const onSubmitButton = () => {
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
      onOk: () => {
        setIsSaveClick(false);
        form.submit();
      },
    });

    // setIsSaveClick(false);
    // form.submit();
    // const newRecords = scrapDetails.filter((row: any) => row.IsNew);
    // const existingRecords = scrapDetails.filter((row: any) => !row.IsNew);
    // console.log("Form Submitted with Values:", {
    //   newRecords,
    //   existingRecords,
    // });
  };

  const onFinish = async (values: any) => {
    setLoading(true);
    await form
      .validateFields()
      .then(() => {
        console.log("done");

        const newScrapDetailsRecords = scrapDetails
          .filter((row: ScrapMasterDetailsModel) => row.IsNew)
          .map((row: ScrapMasterDetailsModel) => ({
            ScrapDetailsId: 0,
            ScrapId: 0,
            Description: row.Description,
            MaterialCode: row.MaterialCode,
            Quantity: row.Quantity,
            UOMId: row.UOMId,
            SAPAreaId: row.SAPAreaId,
            GlCode: row.GlCode,
            Memo: row.Memo,
          }));

        const existingScrapDetailsRecords = scrapDetails
          .filter((row: ScrapMasterDetailsModel) => !row.IsNew)
          .map((row: ScrapMasterDetailsModel) => ({
            ScrapDetailsId: row.ScrapDetailsId,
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

        console.log("Form Submitted with Values:", {
          newScrapDetailsRecords,
          existingScrapDetailsRecords,
        });

        let data = {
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
          IsSubmit: isSaveClick,
          UserId: user?.employeeId,
          ScrapMasterAttachmentAdds: fileList ? mapFiles(fileList) : [],
          ScrapMasterDetailsAdds: allScrapDetailsRecords ?? [],
          ReUseScrapMasterDetailsAdds: [],
        };
        debugger;
        setLoading(true);
        scrapMasterAddOrUpdate(data)
          .then(async (response) => {
            setLoading(false);

            const getResObj = response.Data;
            const ScrapId = getResObj.ScrapId;
            //console.log(getResObj);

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
      .then((error) => {
        setLoading(false);
      });
  };

  const mapScrapMasterAttachments = (attachments: any[]) => {
    return attachments.map((fileObj) => {
      return {
        uid: fileObj.ScrapAttachmentId, // Unique ID of the file
        name: fileObj.DocumentName, // File name
        status: "done", // Status of the upload (done, uploading, etc.)
        url: null, // You can set this if you have a URL for the file
      };
    });
  };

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
          await addScrapMasterAttchment(user?.employeeId.toString() ?? "", {
            ScrapId: id,
            DocumentName: uploadFileItem.name,
            //CreatedBy: user?.employeeId,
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

  // Handle file removal
  const handleRemove = async (file: any) => {
    const confirm = await DeleteFileModal(file.name);
    if (confirm) {
      if (isEditMode && file.status == "done") {
        setLoading(true);
        deleteScrapMasterAttchment(file.uid)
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

  const loadData = (): void => {
    if (isEditMode || isViewMode) {
      setLoading(true);
      getScrapMasterById(id!)
        .then((data) => {
          setLoading(false);
          const returnValue = data.Data;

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
          });

          if (returnValue.CategoryId > 0) {
            setCategortyEvent(returnValue.CategoryId);
          }

          let bindScrapMasterDetailsView = returnValue.ScrapMasterDetailsView;
          if (
            bindScrapMasterDetailsView &&
            Array.isArray(bindScrapMasterDetailsView)
          ) {
            setScrapDetails(bindScrapMasterDetailsView);
          }
        })
        .catch((error) => {
          setLoading(false);
        });
    }
  };

  React.useEffect(() => {
    loadData();
  }, [isEditMode, isViewMode]);

  const getKeyFromTabState = (tabState: string): string => {
    switch (tabState) {
      case TAB_NAME.HISTORY:
        return TAB_KEYS.HISTORY;
      case TAB_NAME.WORKFLOW:
        return TAB_KEYS.WORKFLOW;
      default:
        return TAB_KEYS.FORM;
    }
  };

  // const handleTabChange = (key: string) => {
  //   navigate("/", {
  //     state: {
  //       currentTabState:
  //         key == TAB_KEYS.FORM
  //           ? TAB_NAME.FORM
  //           : key == TAB_KEYS.HISTORY
  //           ? TAB_NAME.HISTORY
  //           : key == TAB_KEYS.WORKFLOW
  //           ? TAB_NAME.WORKFLOW
  //           : TAB_NAME.FORM,
  //     },
  //   });
  // };

  const operations = (
    <span>
      <Button
        type="primary"
        className="btn btn-primary mb-8"
        onClick={() => onSaveButton()}
        icon={
          <span style={{ marginRight: "5px" }}>
            <FontAwesomeIcon className="me-1 mt-50" icon={faSave} />
          </span>
        }
        style={{ marginRight: "10px" }} // Add margin here
        disabled={isViewMode}
      >
        Save
      </Button>
      <Button
        type="primary"
        className="btn btn-primary mb-8"
        onClick={() => onSubmitButton()}
        icon={
          <span style={{ marginRight: "5px" }}>
            <FontAwesomeIcon className="me-1 mt-50" icon={faPaperPlane} />
          </span>
        }
        disabled={isViewMode}
      >
        Submit
      </Button>
    </span>
  );

  const items: TabsProps["items"] = [
    {
      key: "1",
      label: "Form",
      children: (
        <ScrapTicketForm
          form={form}
          scrapDetails={scrapDetails}
          setScrapDetails={setScrapDetails}
          // scrapDetailv2={scrapDetailv2}
          // setScrapDetailsv2={setScrapDetailsv2}
          isEditMode={isEditMode}
          isViewMode={isViewMode}
          onFinish={onFinish}
          fileList={fileList}
          handleUpload={handleUpload}
          handleRemove={handleRemove}
          intialFolderName={intialFolderName}
          id={id}
          categoryEvent={categoryEvent}
        />
      ),
    },
    // {
    //   key: "2",
    //   label: "My Approved Approvals",
    //   children: <>2</>,
    // },
    // {
    //   key: "3",
    //   label: "My Approvals Requests",
    //   children: <>3</>,
    // },
  ];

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
            //onChange={handleTabChange}
            activeKey={getKeyFromTabState(currentTabState)}
          />
        </div>
      </div>
      <Spin spinning={loading} fullscreen />
    </PageLayout>
  );
};

export default ScrapTicketMain;
