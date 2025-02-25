import React, { useState } from "react";
import { Button, Modal, Input, Form, Select } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { UserContext } from "../../context/userContext";
import displayjsx from "../../utils/displayjsx";
import {
  IGetAllEmployee,
  useGetAllEmployee,
} from "../../api/query/getAllEmployee";
import { IGetCurrentApproverTask } from "../../api/query/getCurrentApproverTask";
import SaveAndSubmitModal from "./saveModal";

const { Option } = Select;

interface WorkFlowButtonsProps {
  onApprove: (comment: string) => Promise<void>;
  onAskToAmend: (comment: string) => Promise<void>;
  onPullBack: (comment: string) => Promise<void>;
  onIGAction: (action: string) => Promise<void>;
  currentApproverTask?: IGetCurrentApproverTask | null;
  existingScrapMaster: any;
  isFormModified: boolean;
  onDelegate: (userId: string, comment: string) => Promise<void>;
  isFromAllRequest?: boolean | null;
}

const WorkFlowButtons: React.FC<WorkFlowButtonsProps> = ({
  onApprove,
  onAskToAmend,
  onPullBack,
  onIGAction,
  currentApproverTask,
  existingScrapMaster,
  isFormModified,
  onDelegate,
  isFromAllRequest,
}) => {
  const location = useLocation();
  const navigate = useNavigate();
  const { isApproverRequest } = location.state || {};
  const [approverRequest, setApproverRequest] =
    React.useState(isApproverRequest);
  const [showWorkflowBtns, setShowWorkflowBtns] =
    React.useState<boolean>(false);
  const [isModalVisible, setIsModalVisible] = useState(false);
  const [actionType, setActionType] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [form] = Form.useForm();
  const user = React.useContext(UserContext);

  const [selectedOwner, setSelectedOwner] = React.useState<number | null>(null);
  const [empData, setEmpData] = React.useState<IGetAllEmployee[]>([]);
  const [empVisibale, setEmpVisibale] = useState(false);

  const useGetAllEmployeeMutation = useGetAllEmployee();

  React.useEffect(() => {
    // Check if this is an approver request based on the `isApproverRequest` variable
    if (isApproverRequest) {
      setApproverRequest(true); // Set the approver request state to true
    }

    // Get URL parameters from the current window location
    const params = new URLSearchParams(window.location.search);
    const actionValue = params.get("action"); // Extract the `action` parameter value

    // If `action` parameter exists in the URL, proceed with parameter removal and navigation
    if (actionValue) {
      // Remove specified Outlook parameters that are no longer needed
      params.delete("action");
      params.delete("CT");
      params.delete("OR");
      params.delete("CID");

      // Update component state to indicate this is an approver request
      setApproverRequest(true);

      // Use `navigate` to replace the URL with the cleaned parameters, and set tab state
      navigate(location.pathname, {
        state: {
          currentTabState: "isApproverRequest",
        },
        replace: true, // Replace history to avoid re-adding these parameters on back navigation
      });
    }
  }, []); // Empty dependency array to run only on component mount

  React.useEffect(() => {
    setShowWorkflowBtns(
      !!currentApproverTask && currentApproverTask?.workflowId !== 0
    );
  }, [currentApproverTask]);

  // Handle opening the modal for comment input
  const handleClick = (type: string) => {
    setEmpVisibale(false);
    setActionType(type);
    if (type === "delegate") {
      setEmpVisibale(true);
    }
    form.resetFields();
    setSelectedOwner(null);
    setEmpData([]);
    setLoading(true);
    useGetAllEmployeeMutation
      .mutateAsync()
      .then((data) => {
        setLoading(false);
        let returnData = data.Data;
        setEmpData(returnData); // Set fetched section data
      })
      .catch((err) => {
        setLoading(false);
      });
    setIsModalVisible(true); // Open comment modal
  };

  // Handle the submit action after getting the comment
  const handleSubmit = async () => {
    let delegateUser = selectedOwner;
    if (actionType === "delegate" && delegateUser == null) {
      void displayjsx.showErrorMsg("Please select delegate user");
      return false;
    }

    const values = await form.validateFields(); // Validate form fields
    const comment = values.comment; // Get the validated comment

    try {
      setLoading(true);
      if (actionType === "approve") {
        await onApprove(comment);
      } else if (actionType === "amend") {
        await onAskToAmend(comment);
      } else if (actionType === "pullback") {
        await onPullBack(comment);
      } else if (actionType === "delegate") {
        await onDelegate(selectedOwner?.toString() ?? "", comment);
      }
    } catch (errorInfo) {
      console.log("Validation Failed:", errorInfo); // Handle validation failure
    } finally {
      setLoading(false);
      setIsModalVisible(false);
      form.resetFields(); // Clear form after submission
    }
  };

  // Determine the modal okText based on action type
  const getOkText = () => {
    if (actionType === "approve") return "Approve";
    if (actionType === "amend") return "Ask to Amend";
    if (actionType === "pullback") return "Pull Back";
    if (actionType === "delegate") return "Delegate";
    return "Submit"; // Fallback
  };

  const onSaveButton = async (action: string) => {
    const confirm = await SaveAndSubmitModal(
      "Are you sure you want to save the Document Number?"
    );
    if (confirm) {
      await onIGAction(action);
    }

    // Modal.confirm({
    //   title: "Are you sure you want to save the Document Number",
    //   icon: (
    //     <FontAwesomeIcon
    //       icon={faCircleExclamation}
    //       style={{ marginRight: "10px", marginTop: "5px" }}
    //     />
    //   ),
    //   okText: "Yes",
    //   cancelText: "No",
    //   okType: "primary",
    //   okButtonProps: { className: "btn btn-primary save-btn" },
    //   cancelButtonProps: { className: "btn-outline-primary no-btn" },
    //   onOk: async () => {
    //     await onIGAction(action);
    //   },
    // });
  };

  const onSubmitButton = async (action: string) => {
    const confirm = await SaveAndSubmitModal(
      "Are you sure you want to submit the Document Number?"
    );
    if (confirm) {
      await onIGAction(action);
    }
    // Modal.confirm({
    //   title: "Are you sure you want to submit the Document Number?",
    //   icon: (
    //     <FontAwesomeIcon
    //       icon={faCircleExclamation}
    //       style={{ marginRight: "10px", marginTop: "5px" }}
    //     />
    //   ),
    //   okText: "Yes",
    //   cancelText: "No",
    //   okType: "primary",
    //   okButtonProps: { className: "btn btn-primary save-btn" },
    //   cancelButtonProps: { className: "btn-outline-primary no-btn" },
    //   onOk: async () => {
    //     await onIGAction(action);
    //   },
    // });
  };

  return (
    <>
      {existingScrapMaster?.Status == "InReview" &&
        user?.isAdmin &&
        isFromAllRequest && (
          <Button
            type="primary"
            variant="solid"
            onClick={() => {
              isFormModified && handleClick("delegate");
            }}
            style={{ marginRight: "10px" }}
          >
            Delegate
          </Button>
        )}
      {/* Action Buttons */}
      {showWorkflowBtns &&
      approverRequest &&
      currentApproverTask?.seqNumber != 2 &&
      currentApproverTask?.seqNumber != 5 ? (
        <>
          <Button
            color="primary"
            variant="solid"
            onClick={() => {
              isFormModified && handleClick("approve");
            }}
            style={{ marginRight: "10px" }}
          >
            Approve
          </Button>

          <Button
            color="primary"
            variant="solid"
            onClick={() => {
              isFormModified && handleClick("amend");
            }}
            style={{ marginRight: "10px" }}
          >
            Ask to Amend
          </Button>
        </>
      ) : null}

      {showWorkflowBtns &&
      approverRequest &&
      (currentApproverTask?.seqNumber == 2 ||
        currentApproverTask?.seqNumber == 5) ? (
        <>
          <Button
            color="primary"
            variant="solid"
            onClick={async () => {
              isFormModified && (await onSaveButton("save"));
            }}
            style={{ marginRight: "10px" }}
          >
            Save
          </Button>
          <Button
            color="primary"
            variant="solid"
            onClick={async () => {
              isFormModified && (await onSubmitButton("submit"));
            }}
            style={{ marginRight: "10px" }}
          >
            Submit
          </Button>
        </>
      ) : null}

      {existingScrapMaster?.IsSubmit &&
      existingScrapMaster?.Status !== "UnderAmendment" &&
      existingScrapMaster?.Status !== "Closed" &&
      existingScrapMaster?.Status !== "Completed" &&
      existingScrapMaster?.Status !== "Approved" &&
      user?.employeeId === existingScrapMaster?.UserId &&
      existingScrapMaster?.SeqNumber < 5 &&
      !isApproverRequest ? (
        <Button
          color="primary"
          variant="solid"
          onClick={() => handleClick("pullback")}
        >
          Pullback
        </Button>
      ) : null}

      {/* Comment Modal */}
      <Modal
        open={isModalVisible}
        onCancel={() => setIsModalVisible(false)}
        onOk={handleSubmit}
        confirmLoading={loading}
        okText={getOkText()} // Dynamic okText based on action type
        cancelText="Cancel"
      >
        <Form form={form} layout="vertical">
          {empVisibale && (
            <Form.Item
              label="Select Delegate User"
              rules={[{ required: true, message: "Please select an option!" }]}
            >
              <Select
                placeholder="Please Select or Serach a Delegate User"
                value={selectedOwner}
                onChange={(value: number) => setSelectedOwner(value)} // Set the selected section
                showSearch // Enable search
                filterOption={
                  (input, option: any) =>
                    option?.children &&
                    option.children.toLowerCase().includes(input.toLowerCase()) // Check if option.children exists
                }
                optionFilterProp="children" // Define which property to filter by
                style={{ width: "100%" }}
              >
                {empData.map((emp) => (
                  <Option key={emp.EmployeeID} value={emp.EmployeeID}>
                    {`${emp.EmployeeName} ( ${emp.Email} )`}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          )}

          <Form.Item
            label="Comments"
            name="comment"
            rules={[{ required: true, max: 500 }]} // Validation rule
          >
            <Input.TextArea
              rows={4}
            />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};

export default WorkFlowButtons;
