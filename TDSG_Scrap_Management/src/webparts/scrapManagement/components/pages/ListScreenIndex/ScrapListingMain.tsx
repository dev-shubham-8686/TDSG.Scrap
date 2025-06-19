import React from "react";
import { Badge, Button, Tabs, TabsProps, Tooltip } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCirclePlus } from "@fortawesome/free-solid-svg-icons";
import PageLayout from "../../pageLayout/PageLayout";
import MyReqTab from "./MyReqTab";
import AllReqTab from "./AllReqTab";
import MyApproveTab from "./MyApproveTab";
import { UserContext } from "../../../context/userContext";
import { usegGetInReviewCountAsync } from "../../../api/query/getInReviewCountAsync";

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
  const user = React.useContext(UserContext);
  const currentTabState =
    location.state?.currentTabState || TAB_NAME.MY_REQUESTS_TAB;
  const [inReviewCount, setInReviewCount] = React.useState<number | null>(null);

  const usegGetInReviewCountOfMutation = usegGetInReviewCountAsync();

  React.useEffect(() => {
    usegGetInReviewCountOfMutation
      .mutateAsync()
      .then((data) => {
        setInReviewCount(data.Data);
      })
      .catch((err) => {
        console.error("Error fetching data:", err);
      });
  }, []);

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

  // const operations = (
  //   <span>
  //     {currentTabState === TAB_NAME.MY_REQUESTS_TAB && (
  //       <span>
  //         <Button
  //           type="primary"
  //           className="btn btn-primary mb-8"
  //           onClick={() =>
  //             navigate("/form/create", {
  //               state: {
  //                 isFromMyRequest: true,
  //               },
  //             })
  //           }
  //           icon={
  //             <span style={{ marginRight: "2px" }}>
  //               <FontAwesomeIcon className="me-1 mt-50" icon={faCirclePlus} />
  //             </span>
  //           }
  //         >
  //           New Request
  //         </Button>
  //       </span>
  //     )}
  //   </span>
  // );

  const items: TabsProps["items"] = [
    {
      key: TAB_KEYS.MY_REQUESTS_KEY,
      label: "My Requests",
      children: <MyReqTab />,
    },
    {
      key: TAB_KEYS.APPROVED_REQUESTS_KEY,
      label: (
        <span style={{ display: "inline-block", paddingBottom: 2 }}>
          My Approvals{" "}
          {inReviewCount && inReviewCount > 0 && (
            <Tooltip title={`You have ${inReviewCount} items in review`}>
              <Badge count={inReviewCount} offset={[5, -2]} showZero={false} />
            </Tooltip>
          )}
        </span>
      ),
      children: <MyApproveTab />,
    },
  ];

  if (user?.isFromIGTeam) {
    items.push({
      key: TAB_KEYS.ALL_REQUESTS_KEY,
      label: (
        <span style={{ display: "inline-block", paddingBottom: 2 }}>
          All Requests
        </span>
      ),
      children: <AllReqTab />,
    });
  }

  return (
    <PageLayout title={"Scrap Management and Material Accounting"}>
      <div>
        <div className="p-4">
          <Tabs
            tabBarExtraContent={
              <div style={{ display: "flex", alignItems: "center" }}>
                {currentTabState === TAB_NAME.MY_REQUESTS_TAB && (
                  <Button
                    type="primary"
                    className="btn btn-primary"
                    onClick={() =>
                      navigate("/form/create", {
                        state: { isFromMyRequest: true },
                      })
                    }
                    icon={
                      <span style={{ marginRight: "4px" }}>
                        <FontAwesomeIcon icon={faCirclePlus} />
                      </span>
                    }
                  >
                    New Request
                  </Button>
                )}
              </div>
            }
            items={items}
            onChange={handleTabChange}
            activeKey={getKeyFromTabState(currentTabState)}
            destroyInactiveTabPane={true}
          />
        </div>
      </div>
    </PageLayout>
  );
};

export default ScrapListingMain;
