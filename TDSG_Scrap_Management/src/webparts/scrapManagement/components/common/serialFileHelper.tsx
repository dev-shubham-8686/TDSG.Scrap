export const MAX_FILES = 1;
export const MAX_FILE_SIZE_MB = 10;
export const ALLOWED_FILE_TYPES = [
  "application/vnd.ms-excel",
  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
];

export const validateSerialFile = (
  file: any,
  serialFileList: any[],
  uniqueFileName: string,
  displayjsx: any
) => {
  // Check if the file with the same name already exists in the serialFileList
  const isDuplicate = serialFileList.some(
    (existingFile: any) => existingFile.name === uniqueFileName
  );

  if (isDuplicate) {
    void displayjsx.showErrorMsg(
      `File with the name "${uniqueFileName}" already exists.`
    );
    return false;
  }

  // Validate the maximum file count
  if (serialFileList.length >= MAX_FILES) {
    void displayjsx.showErrorMsg(`Cannot upload more than ${MAX_FILES} files.`);
    return false;
  }

  // Validate file size (convert size from bytes to MB)
  const fileSizeInMB = file.size / (1024 * 1024);
  if (fileSizeInMB > MAX_FILE_SIZE_MB) {
    void displayjsx.showErrorMsg(
      `File "${uniqueFileName}" exceeds the size limit of ${MAX_FILE_SIZE_MB} MB.`
    );
    return false;
  }

  // Validate file type
  const isAllowedFileType = ALLOWED_FILE_TYPES.some(
    (type) => type === file.type
  );

  if (!isAllowedFileType) {
    void displayjsx.showErrorMsg(`File type not supported. Allowed types are: Excel.`);
    return false;
  }

  return true;
};
