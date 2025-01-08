import React, { useState } from "react";
import { Button, Form, Tabs, TabsProps } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faPaperPlane, faSave } from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";
import { LeftCircleFilled } from "@ant-design/icons";
import ScrapTicketForm from "./ScrapTicketForm";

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

const ScrapTicketMain: React.FC<ScrapTicketMainProps> = (isViewMode) => {
  const navigate = useNavigate();
  const location = useLocation();
  const currentTabState = location.state?.currentTabState || TAB_NAME.FORM;
  const initialScrapDetails: any = [
    // {
    //   Id: 1,
    //   Description: "test",
    //   Category: [{ Id: 1, title: "First" }],
    //   SerialNumbers: Array(4).fill({ Name: "12" }), // Ensure 5 blank fields
    // },
  ];

  const initialScrapDetailsv2: any = [
    // {
    //   Id: 1,
    //   Description: "test",
    //   Category: [{ Id: 1, title: "First" }],
    //   SerialNumbers: Array(4).fill({ Name: "12" }), // Ensure 5 blank fields
    // },
  ];
  const [form] = Form.useForm();
  const [scrapDetails, setScrapDetails] = useState(initialScrapDetails);
  const [scrapDetailv2, setScrapDetailsv2] = useState(initialScrapDetailsv2);

  const onAddRequest = () => {
    const newRecords = scrapDetails.filter((row: any) => row.isNew);
    const existingRecords = scrapDetails.filter((row: any) => !row.isNew);
    console.log("Form Submitted with Values:", {
      newRecords,
      existingRecords,
    });

    
  };

  // const onAddRequestv2 = () => {
  //   const newRecords = scrapDetailv2.filter((row: any) => row.isNew);
  //   const existingRecords = scrapDetailv2.filter((row: any) => !row.isNew);
  //   console.log("Form Submitted with Values:", {
  //     newRecords,
  //     existingRecords,
  //   });
  // };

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

  const handleTabChange = (key: string) => {
    navigate("/", {
      state: {
        currentTabState:
          key == TAB_KEYS.FORM
            ? TAB_NAME.FORM
            : key == TAB_KEYS.HISTORY
            ? TAB_NAME.HISTORY
            : key == TAB_KEYS.WORKFLOW
            ? TAB_NAME.WORKFLOW
            : TAB_NAME.FORM,
      },
    });
  };

  const operations = (
    <span>
      <Button
        type="primary"
        className="btn btn-primary mb-8"
        onClick={() => onAddRequest()}
        icon={
          <span style={{ marginRight: "5px" }}>
            <FontAwesomeIcon className="me-1 mt-50" icon={faSave} />
          </span>
        }
        style={{ marginRight: "10px" }} // Add margin here
      >
        Save
      </Button>
      <Button
        type="primary"
        className="btn btn-primary mb-8"
        onClick={() => onAddRequest()}
        icon={
          <span style={{ marginRight: "5px" }}>
            <FontAwesomeIcon className="me-1 mt-50" icon={faPaperPlane} />
          </span>
        }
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
          scrapDetailv2={scrapDetailv2}
          setScrapDetailsv2={setScrapDetailsv2}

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
                navigate("/");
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
            activeKey={getKeyFromTabState(currentTabState)}
          />
        </div>
      </div>
    </PageLayout>
  );
};

export default ScrapTicketMain;
