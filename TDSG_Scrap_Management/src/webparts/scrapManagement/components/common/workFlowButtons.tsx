import React, { useState } from "react";
import { Button, Modal, Input, Form, Select, Checkbox, Radio } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { UserContext } from "../../context/userContext";
import displayjsx from "../../utils/displayjsx";
import {
  IGetAllEmployee,
  useGetAllEmployee,
} from "../../api/query/getAllEmployee";
import { IGetCurrentApproverTask } from "../../api/query/getCurrentApproverTask";
import { WORKFLOW_STEPS } from "../../GLOBAL_CONSTANT";

const { Option } = Select;

interface WorkFlowButtonsProps {
  onApprove: (comment: string) => Promise<void>;
  onAskToAmend: (comment: string, IsSapReversal: boolean) => Promise<void>;
  onPullBack: (comment: string) => Promise<void>;
  onIGAction: (action: string) => Promise<void>;
  currentApproverTask?: IGetCurrentApproverTask | null;
  existingScrapMaster: any;
  isFormModified: boolean;
  onDelegate: (userId: string, comment: string) => Promise<void>;
  isFromAllRequest?: boolean | null;
  IsReadAttachedDoc?: boolean;
  onReject: (comment: string) => Promise<void>;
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
  IsReadAttachedDoc,
  onReject,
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
          isApproverRequest: true,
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
    const IsSapReversal = values.IsSapReversal === "yes" ? true : false;

    try {
      setLoading(true);
      if (actionType === "approve") {
        await onApprove(comment);
      } else if (actionType === "amend") {
        await onAskToAmend(comment, IsSapReversal);
      } else if (actionType === "pullback") {
        await onPullBack(comment);
      } else if (actionType === "delegate") {
        await onDelegate(selectedOwner?.toString() ?? "", comment);
      } else if (actionType === "reject") {
        await onReject(comment);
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
    if (actionType === "reject") return "Reject";
    return "Submit"; // Fallback
  };

  // const onSaveButton = async (action: string) => {
  //   const confirm = await SaveAndSubmitModal(
  //     "Are you sure you want to save the Document Number?"
  //   );
  //   if (confirm) {
  //     await onIGAction(action);
  //   }
  // };

  // const onSubmitButton = async (action: string) => {
  //   const confirm = await SaveAndSubmitModal(
  //     "Are you sure you want to submit the Document Number?"
  //   );
  //   if (confirm) {
  //     await onIGAction(action);
  //   }
  // };

  return (
    <>
      {existingScrapMaster?.Status == "InReview" &&
        (user?.isFromIGTeam || user?.isAdmin) &&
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
      {showWorkflowBtns && approverRequest ? (
        //&& currentApproverTask?.seqNumber != WORKFLOW_STEPS.Second_IG &&
        //currentApproverTask?.seqNumber != WORKFLOW_STEPS.Fifth_IG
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
          {user?.isFromIGTeam && (
            <Button
              color="primary"
              variant="solid"
              onClick={() => {
                isFormModified && handleClick("reject");
              }}
              style={{ marginRight: "10px" }}
            >
              Reject
            </Button>
          )}
        </>
      ) : null}

      {/* {false && showWorkflowBtns &&
      approverRequest &&
      (currentApproverTask?.seqNumber == WORKFLOW_STEPS.Second_IG ||
        currentApproverTask?.seqNumber == WORKFLOW_STEPS.Fifth_IG) ? (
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
      ) : null} */}

      {existingScrapMaster?.IsSubmit &&
      existingScrapMaster?.Status !== "UnderAmendment" &&
      existingScrapMaster?.Status !== "Closed" &&
      existingScrapMaster?.Status !== "Completed" &&
      existingScrapMaster?.Status !== "Approved" &&
      existingScrapMaster?.Status !== "Rejected" &&
      user?.employeeId === existingScrapMaster?.UserId &&
      existingScrapMaster?.SeqNumber < WORKFLOW_STEPS.Fourth_IG &&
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
        maskClosable={false}
      >
        <Form form={form} layout="vertical">
          {empVisibale && (
            <Form.Item
              label="Select Delegate User"
              rules={[{ required: true, message: "Please select an option!" }]}
            >
              <Select
                placeholder="Search by Name, Email, or Employee Code"
                value={selectedOwner}
                onChange={(value: number) => setSelectedOwner(value)}
                showSearch
                filterOption={(input, option: any) => {
                  const searchText = input.toLowerCase();
                  return (
                    option?.["data-empname"]
                      ?.toLowerCase()
                      .includes(searchText) ||
                    option?.["data-empemail"]
                      ?.toLowerCase()
                      .includes(searchText) ||
                    option?.["data-empcode"]?.toLowerCase().includes(searchText)
                  );
                }}
                optionFilterProp="children"
                style={{ width: "100%" }}
              >
                {empData.map((emp) => (
                  <Option
                    key={emp.EmployeeID}
                    value={emp.EmployeeID}
                    data-empname={emp.EmployeeName}
                    data-empemail={emp.Email}
                    data-empcode={emp.EmployeeCode}
                  >
                    {`${emp.EmployeeName} (${emp.Email})`}
                  </Option>
                ))}
              </Select>
            </Form.Item>
          )}
          {/* Checkbox for document confirmation */}

          {IsReadAttachedDoc && actionType === "approve" && (
            <Form.Item
              name="confirmRead"
              valuePropName="checked"
              rules={[
                {
                  required: true,
                  message: "You must confirm reading the attached documents!",
                },
              ]}
            >
              <Checkbox>
                I have read all the attached documents carefully
              </Checkbox>
            </Form.Item>
          )}

          {/* SAP Quantity Reversal (Only for Amend action) */}
          {actionType === "amend" && (
            <Form.Item
              label="SAP Quantity should be reversed or not?"
              name="IsSapReversal"
              rules={[{ required: true, message: "Please select an option!" }]} // Mandatory validation
            >
              <Radio.Group>
                <Radio value="yes">Yes</Radio>
                <Radio value="no">No</Radio>
              </Radio.Group>
            </Form.Item>
          )}

          <Form.Item
            label="Comments"
            name="comment"
            rules={[{ required: true, max: 500 }]} // Validation rule
          >
            <Input.TextArea rows={4} />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};

export default WorkFlowButtons;
