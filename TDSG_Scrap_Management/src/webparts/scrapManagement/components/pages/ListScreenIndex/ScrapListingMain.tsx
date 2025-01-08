import React from "react";
import { Button, Tabs, TabsProps } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCirclePlus } from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";
import MyPendingReqTab from "./MyPendingReqTab";

const TAB_KEYS = {
  PENDING_REQUESTS: "1",
  APPROVED_REQUESTS: "2",
  MY_APPROVALS: "3",
};

const TAB_NAME = {
  PENDING_REQUESTS: "pendingReqTab",
  APPROVED_REQUESTS: "approvedReqTab",
  MY_APPROVALS: "myApprovalsTab",
};

const ScrapListingMain: React.FC = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const currentTabState =
    location.state?.currentTabState || TAB_NAME.PENDING_REQUESTS;

  const getKeyFromTabState = (tabState: string): string => {
    switch (tabState) {
      case TAB_NAME.APPROVED_REQUESTS:
        return TAB_KEYS.APPROVED_REQUESTS;
      case TAB_NAME.MY_APPROVALS:
        return TAB_KEYS.MY_APPROVALS;
      default:
        return TAB_KEYS.PENDING_REQUESTS;
    }
  };

  const handleTabChange = (key: string) => {
    navigate("/", {
      state: {
        currentTabState:
          key == TAB_KEYS.PENDING_REQUESTS
            ? TAB_NAME.PENDING_REQUESTS
            : key == TAB_KEYS.APPROVED_REQUESTS
            ? TAB_NAME.APPROVED_REQUESTS
            : key == TAB_KEYS.MY_APPROVALS
            ? TAB_NAME.MY_APPROVALS
            : TAB_NAME.PENDING_REQUESTS,
      },
    });
  };

  const operations = (
    <span>
      {/* <Button
        type="primary"
        className="btn btn-primary mb-8"
        onClick={() => navigate("/form/create")}
        icon={
          <span style={{ marginRight: "5px" }}>
            <FontAwesomeIcon className="me-1 mt-50" icon={faHeadset} />
          </span>
        }
        style={{ marginRight: "10px" }} // Add margin here
      >
        Substitute
      </Button> */}
      <Button
        type="primary"
        className="btn btn-primary mb-8"
        onClick={() => navigate("/form/create")}
        icon={
          <span style={{ marginRight: "5px" }}>
            <FontAwesomeIcon className="me-1 mt-50" icon={faCirclePlus} />
          </span>
        }
      >
        New Request
      </Button>
    </span>
  );

  const items: TabsProps["items"] = [
    {
      key: "1",
      label: "My Pending Requests",
      children: <MyPendingReqTab />,
    },
    {
      key: "2",
      label: "My Approved Approvals",
      children: <>2</>,
    },
    {
      key: "3",
      label: "All Requests",
      children: <>3</>,
    },
  ];

  return (
    <PageLayout title={"Scrap Management and Material Accounting"}>
      <div>
        <div className="p-4">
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

export default ScrapListingMain;
