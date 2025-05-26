import React, { useState, useImperativeHandle, forwardRef } from "react";
import { Modal, DatePicker, Form, Row, Col, Spin } from "antd";
import dayjs from "dayjs";
import { UserContext } from "../../context/userContext";
import isSameOrAfter from "dayjs/plugin/isSameOrAfter";
import { useGetExportToExcelWithDateRange } from "../../api/query/getExportToExcelWithDateRange";
import { downloadExcelFileListing } from "../../api/utility/utility";
import displayjsx from "../../utils/displayjsx";
import { HelperMessages } from "../../utils/helper";

interface ExportToExcelProps {
  type: string;
}

dayjs.extend(isSameOrAfter);

const ExportToExcel = forwardRef(({ type }: ExportToExcelProps, ref) => {
  const [isModalVisible, setIsModalVisible] = useState(false);
  const [excelLoading, setExcelLoading] = useState(false);
  const [form] = Form.useForm();
  const user = React.useContext(UserContext);

  const useGetExportToExcelWithDateRangeMutation =
    useGetExportToExcelWithDateRange();
  // Expose some methods to the parent via ref
  useImperativeHandle(ref, () => ({
    openModal() {
      setIsModalVisible(true);
    },
    closeModal() {
      setIsModalVisible(false);
    },
  }));

  const handleCancel = () => {
    setIsModalVisible(false);
    form.resetFields();
  };

  const handleOk = async () => {
    try {
      setExcelLoading(true);
      const values = await form.validateFields();
      const fromDate = values.fromDate
        ? dayjs(values.fromDate).format("YYYY-MM-DD")
        : "";
      const toDate = values.toDate
        ? dayjs(values.toDate).format("YYYY-MM-DD")
        : "";

      useGetExportToExcelWithDateRangeMutation
        .mutateAsync({
          fromDate,
          toDate,
          employeeId: user?.employeeId.toString() ?? "",
          type,
        })
        .then((data) => {
          setExcelLoading(false);

          downloadExcelFileListing(data.Data);
          void displayjsx.showSuccess(HelperMessages.ExcelExportMsg);
        })
        .catch((err) => {
          setExcelLoading(false);
        });
      setIsModalVisible(false);
      form.resetFields();
    } catch (error) {
      console.error("Form validation failed:", error);
    } finally {
      setExcelLoading(false);
    }
  };

  const minDate = dayjs("1753-01-01");
  const maxDate = dayjs("9999-01-01");

  return (
    <>
      <Spin spinning={excelLoading} fullscreen />
      <Modal
        title="Export to Excel"
        open={isModalVisible}
        onCancel={handleCancel}
        onOk={handleOk}
        confirmLoading={excelLoading}
        okText="Submit"
        cancelText="Cancel"
        maskClosable={false}
      >
        <Form form={form} layout="vertical">
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="From Date"
                name="fromDate"
                rules={[
                  { required: true, message: "Please select the From Date" },
                ]}
              >
                <DatePicker
                  style={{ width: "95%" }}
                  format={"DD-MM-YYYY"}
                  disabledDate={(current) =>
                    current &&
                    (current.isBefore(minDate) || current.isAfter(maxDate))
                  }
                />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="To Date"
                name="toDate"
                rules={[
                  { required: true, message: "Please select the To Date" },
                  ({ getFieldValue }) => ({
                    validator(_, value) {
                      const fromDate = getFieldValue("fromDate");
                      if (
                        !value ||
                        !fromDate ||
                        dayjs(value).isSameOrAfter(fromDate)
                      ) {
                        return Promise.resolve();
                      }
                      return Promise.reject(
                        new Error(
                          "To Date must be equal to or greater than From Date"
                        )
                      );
                    },
                  }),
                ]}
              >
                <DatePicker
                  style={{ width: "95%" }}
                  format={"DD-MM-YYYY"}
                  disabledDate={(current) => {
                    const fromDate = form.getFieldValue("fromDate");
                    return (
                      current &&
                      (current.isBefore(minDate) ||
                        current.isAfter(maxDate) ||
                        (fromDate && current.isBefore(dayjs(fromDate))))
                    );
                  }}
                />
              </Form.Item>
            </Col>
          </Row>
        </Form>
      </Modal>
    </>
  );
});

export default ExportToExcel;
