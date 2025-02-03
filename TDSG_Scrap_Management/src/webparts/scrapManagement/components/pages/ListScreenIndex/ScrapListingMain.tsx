import React from "react";
import { Button, Tabs, TabsProps } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCirclePlus } from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";
import MyReqTab from "./MyReqTab";
import AllReqTab from "./AllReqTab";
import MyApproveTab from "./MyApproveTab";

const TAB_KEYS = {
  MY_REQUESTS_KEY: "1",
  APPROVED_REQUESTS_KEY: "2",
  ALL_REQUESTS_KEY: "3",
};

const TAB_NAME = {
  MY_REQUESTS_TAB: "isFromMyRequest",
  APPROVED_REQUESTS_TAB: "isApproverRequest",
  ALL_REQUESTS_TAB: "isFromAllRequest",
};

const ScrapListingMain: React.FC = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const currentTabState =
    location.state?.currentTabState || TAB_NAME.MY_REQUESTS_TAB;

  const getKeyFromTabState = (tabState: string): string => {
    switch (tabState) {
      case TAB_NAME.APPROVED_REQUESTS_TAB:
        return TAB_KEYS.APPROVED_REQUESTS_KEY;
      case TAB_NAME.ALL_REQUESTS_TAB:
        return TAB_KEYS.ALL_REQUESTS_KEY;
      default:
        return TAB_KEYS.MY_REQUESTS_KEY;
    }
  };

  const handleTabChange = (key: string) => {
    let currentTabState;

    switch (key) {
      case TAB_KEYS.MY_REQUESTS_KEY:
        currentTabState = TAB_NAME.MY_REQUESTS_TAB;
        break;
      case TAB_KEYS.APPROVED_REQUESTS_KEY:
        currentTabState = TAB_NAME.APPROVED_REQUESTS_TAB;
        break;
      case TAB_KEYS.ALL_REQUESTS_KEY:
        currentTabState = TAB_NAME.ALL_REQUESTS_TAB;
        break;
      default:
        currentTabState = TAB_NAME.MY_REQUESTS_TAB;
        break;
    }

    navigate("/", {
      state: { currentTabState },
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
      {currentTabState === TAB_NAME.MY_REQUESTS_TAB && (
        <span>
          <Button
            type="primary"
            className="btn btn-primary mb-8"
            onClick={() =>
              navigate("/form/create", {
                state: {
                  isFromMyRequest: true,
                  //   currentTabState == TAB_NAME.MY_REQUESTS_TAB ? true : false,
                  // isApproverRequest:
                  //   currentTabState == TAB_NAME.APPROVED_REQUESTS_TAB
                  //     ? true
                  //     : false,
                  // isFromAllRequest:
                  //   currentTabState == TAB_NAME.ALL_REQUESTS_TAB ? true : false,
                },
              })
            }
            icon={
              <span style={{ marginRight: "2px" }}>
                <FontAwesomeIcon className="me-1 mt-50" icon={faCirclePlus} />
              </span>
            }
          >
            New Request
          </Button>

          {/* <Button
            type="primary"
            style={{ marginLeft: "4px" }}
            onClick={() => navigate("/masterlist")}
          >
            Master
          </Button> */}
        </span>
      )}
    </span>
  );

  const items: TabsProps["items"] = [
    {
      key: "1",
      label: "My Requests",
      children: <MyReqTab />,
    },
    {
      key: "2",
      label: "My Approved Approvals",
      children: <MyApproveTab />,
    },
    {
      key: "3",
      label: "All Requests",
      children: <AllReqTab />,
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
