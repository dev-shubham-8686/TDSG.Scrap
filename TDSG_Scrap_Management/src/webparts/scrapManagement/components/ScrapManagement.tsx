import * as React from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { HashRouter, Route, Routes } from "react-router-dom";
import type { IScrapManagementProps } from "./IScrapManagementProps";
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
import IgMemberMasterPage from "./pages/MasterIndex/IgMemberMasterPage";
import QcMemberMasterPage from "./pages/MasterIndex/QcMemberMasterPage";

const queryClient = new QueryClient({
  defaultOptions: { queries: { retry: false, refetchOnWindowFocus: false } },
});

document.addEventListener('copy', (e) => {
  if (typeof window !== "undefined" && window !== null) {
    const selection = window.getSelection()?.toString().trim() || ''; 
    // Default to an empty string if selection is undefined

    // Check if clipboardData is not null before using it
    if (e.clipboardData) {
      e.clipboardData.setData('text/plain', selection);
      e.preventDefault();
    }
  }
});

const masterRoutes = [
  { path: "/masterlist/category", element: <CategoryMasterPage /> },
  { path: "/masterlist/subcategory", element: <SubCategoryMasterPage /> },
  { path: "/masterlist/materialtype", element: <MaterialTypeMasterPage /> },
  { path: "/masterlist/plantcode", element: <PlantcodeMasterPage /> },
  { path: "/masterlist/sap", element: <SAPMasterPage /> },
  { path: "/masterlist/uom", element: <UOMMasterPage /> },
  { path: "/masterlist/movementtype", element: <MovementTypeMasterPage /> },
  { path: "/masterlist/productline", element: <ProductLineMasterPage /> },
  { path: "/masterlist/igMemberMaster", element: <IgMemberMasterPage />},
  { path: "/masterlist/qcMemberMaster", element: <QcMemberMasterPage />}
];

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
                {masterRoutes.map(({ path, element }) => (
                  <Route key={path} path={path} element={element} />
                ))}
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
