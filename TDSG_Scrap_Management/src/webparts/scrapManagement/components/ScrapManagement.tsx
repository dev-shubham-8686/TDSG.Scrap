import * as React from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { HashRouter, Route, Routes } from "react-router-dom";
//import "../../../styles/dist/tailwind.css";
//import styles from "./ScrapManagement.module.scss";
import type { IScrapManagementProps } from "./IScrapManagementProps";
//import { escape } from "@microsoft/sp-lodash-subset";
import { WebPartContext } from "../context/webpartContext";
import NotFound from "./pages/notFound";
import ScrapListingMain from "./pages/ListScreenIndex/ScrapListingMain";
import { ConfigProvider } from "antd";
import { UserProvider } from "../context/userContext";
import ScrapTicketMain from "./pages/FormScreenIndex/ScrapTicketMain";
import MasterTab from "./pages/MasterIndex/MasterTab";
import CategoryMasterPage from "./pages/MasterIndex/CategoryMasterPage";
import MaterialTypeMasterPage from "./pages/MasterIndex/MaterialTypeMasterPage";
import PlantcodeMasterPage from "./pages/MasterIndex/PlantcodeMasterPage";
import SAPMasterPage from "./pages/MasterIndex/SAPMasterPage";
import UOMMasterPage from "./pages/MasterIndex/UOMMasterPage";
import MovementTypeMasterPage from "./pages/MasterIndex/MovementTypeMasterPage";
import ProductLineMasterPage from "./pages/MasterIndex/ProductLineMasterPage";
import SubCategoryMasterPage from "./pages/MasterIndex/SubCategoryMasterPage";

const queryClient = new QueryClient();

const ScrapManagement: React.FC<IScrapManagementProps> = ({
  description,
  isDarkTheme,
  environmentMessage,
  hasTeamsContext,
  userDisplayName,
  context,
  userEmail,
}) => {
  return (
    <WebPartContext.Provider value={context}>
      <QueryClientProvider client={queryClient}>
        <ConfigProvider
          theme={{
            token: {
              colorTextDisabled: "var(--color-disabled-text)",
              colorPrimary: "#c50017",
            },
          }}
        >
          <UserProvider userEmail={userEmail}>
            <HashRouter>
              <Routes>
                <Route path="/" element={<ScrapListingMain />} />
                <Route
                  path="/form/create"
                  element={<ScrapTicketMain isViewMode={false} />}
                />
                <Route
                  path="/form/edit/:id"
                  element={<ScrapTicketMain isViewMode={false} />}
                />
                <Route
                  path="/form/view/:id"
                  element={<ScrapTicketMain isViewMode={true} />}
                />
                <Route path="/masterlist" element={<MasterTab />} />
                <Route
                  path="/masterlist/category"
                  element={<CategoryMasterPage />}
                />
                <Route
                  path="/masterlist/subcategory"
                  element={<SubCategoryMasterPage />}
                />
                <Route
                  path="/masterlist/materialtype"
                  element={<MaterialTypeMasterPage />}
                />
                <Route
                  path="/masterlist/plantcode"
                  element={<PlantcodeMasterPage />}
                />
                <Route path="/masterlist/sap" element={<SAPMasterPage />} />
                <Route path="/masterlist/uom" element={<UOMMasterPage />} />
                <Route
                  path="/masterlist/movementtype"
                  element={<MovementTypeMasterPage />}
                />
                <Route
                  path="/masterlist/productline"
                  element={<ProductLineMasterPage />}
                />
                <Route path="*" element={<NotFound />} />
              </Routes>
            </HashRouter>
          </UserProvider>
        </ConfigProvider>
      </QueryClientProvider>
    </WebPartContext.Provider>
  );
};

export default ScrapManagement;
