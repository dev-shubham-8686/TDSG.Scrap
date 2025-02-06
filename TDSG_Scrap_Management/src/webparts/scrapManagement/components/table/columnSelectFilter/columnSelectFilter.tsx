import * as React from "react";
import { ChangeEvent, FC } from "react";
import { Button, Select, Space } from "antd";
import { SearchOutlined } from "@ant-design/icons";
import { FilterDropdownProps } from "antd/es/table/interface";

interface IOption {
  label: string;
  value: string;
}

interface IColumnSelectFilter extends FilterDropdownProps {
  options: IOption[];
}

const ColumnFilter: FC<IColumnSelectFilter> = ({
  selectedKeys,
  setSelectedKeys,
  confirm,
  clearFilters,
  close,
  options,
}) => {
  return (
    <div style={{ padding: 8 }} onKeyDown={(e) => e.stopPropagation()}>
      <Select
        options={options}
        onSelect={(e: ChangeEvent<HTMLInputElement>, option: IOption) => {
          setSelectedKeys(option ? [option.value] : []);
          confirm();
        }}
        style={{ marginBottom: 8, display: "block" }}
      />

      <Space>
        <Button
          type="primary"
          onClick={() => {
            confirm();
          }}
          icon={<SearchOutlined />}
          size="small"
          style={{ width: 90 }}
        >
          Search
        </Button>
        <Button
          onClick={() => {
            setSelectedKeys([]);
            confirm();
          }}
          size="small"
          style={{ width: 90 }}
        >
          Reset
        </Button>
      </Space>
    </div>
  );
};

export default ColumnFilter;
