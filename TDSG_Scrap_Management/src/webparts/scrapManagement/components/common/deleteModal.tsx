import * as React from "react";
import { Modal } from "antd";
import { ExclamationCircleOutlined } from "@ant-design/icons";

const DeleteModal = (message: string): Promise<boolean> => {
  return new Promise((resolve) => {
    Modal.confirm({
      title: "Delete Confirmation",
      content: <p>{message}</p>,
      icon: <ExclamationCircleOutlined style={{ color: "#faad14" }} />,
      okText: "Yes",
      cancelText: "No",
      okType: "primary",
      okButtonProps: { className: "btn btn-primary save-btn" },
      cancelButtonProps: { className: "btn-outline-primary no-btn" },
      onOk: () => resolve(true),
      onCancel: () => resolve(false),
      //centered: true,
    });
  });
};

export default DeleteModal;
