import * as React from "react";
import Header from "../common/header";

interface IPageLayout {
  title: string;
  children: React.ReactNode;
}

const PageLayout: React.FC<IPageLayout> = ({ title, children }) => {
  return (
    <>
      <Header title={title} />
      <div className="p-4 bg-white">{children}</div>
    </>
  );
};

export default PageLayout;
