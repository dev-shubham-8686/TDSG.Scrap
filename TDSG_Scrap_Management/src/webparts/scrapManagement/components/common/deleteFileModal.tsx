import * as React from "react";
import { Modal } from "antd";
import { ExclamationCircleOutlined } from "@ant-design/icons";

const DeleteFileModal = (fileName: string): Promise<boolean> => {
  return new Promise((resolve) => {
    Modal.confirm({
      title: "Delete Confirmation",
      content: (
        <p>
          Do you want to permanently delete the file <strong>{fileName}</strong>
          ?
        </p>
      ),
      icon: <ExclamationCircleOutlined style={{ color: "#dc2626" }} />,
      okText: "Yes",
      cancelText: "No",
      onOk: () => resolve(true),
      onCancel: () => resolve(false),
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
      centered: true,
    });
  });
};

export default DeleteFileModal;
