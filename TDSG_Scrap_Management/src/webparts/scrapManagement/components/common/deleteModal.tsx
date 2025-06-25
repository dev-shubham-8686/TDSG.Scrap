import * as React from "react";
import { Modal } from "antd";
import { ExclamationCircleOutlined } from "@ant-design/icons";

const DeleteModal = (message: string): Promise<boolean> => {
  return new Promise((resolve) => {
    Modal.confirm({
      title: "Delete Confirmation",
      content: <p>{message}</p>,
      icon: <ExclamationCircleOutlined style={{ color: "#dc2626" }} />,
      okText: "Yes",
      cancelText: "No",
      okType: "default",
      okButtonProps: {
        style: {
          backgroundColor: "#dc2626",
          borderColor: "#dc2626",
          color: "white",
        },
      },
      cancelButtonProps: {
        style: {
          borderColor: "#dc2626",
          color: "#dc2626",
        },
      },
      onOk: () => resolve(true),
      onCancel: () => resolve(false),
    });
  });
};

export default DeleteModal;
