export const validateScrapDetails = (
  allScrapDetailsRecords: any[],
  showErrorMsg: (msg: string) => void
) => {
  const missingFields: string[] = [];

  allScrapDetailsRecords.forEach((record) => {
    const errorMessages: string[] = [];

    if (!record.Description?.trim()) errorMessages.push("Description");
    if (!record.MaterialCode?.trim()) errorMessages.push("Material Code");
    if (!record.MaterialId || record.MaterialId <= 0)
      errorMessages.push("Material (Invalid Description Or Code)");
    if (
      record.Quantity == null ||
      record.Quantity === "" ||
      record.Quantity < 0
    )
      errorMessages.push("Quantity (must be a positive number)");
    if (!record.UOM) errorMessages.push("UOM");
    if (!record.SAPAreaId) errorMessages.push("SAP Area");
    //if (!record.GlCode?.trim()) errorMessages.push("GL Code");
    if (!record.Memo?.trim()) errorMessages.push("Memo");

    if (errorMessages.length > 0) {
      missingFields.push(`${"Row"}: ${errorMessages.join(", ")}`);
    }
  });

  if (missingFields.length > 0) {
    showErrorMsg(
      `Please fill the following fields:\n${missingFields.join("\n")}`
    );
    return false;
  }

  return true;
};

export const validateReUseScrapDetails = (
  reuseScrapDetailsRecords: any[],
  showErrorMsg: (msg: string) => void
) => {
  const missingFields: string[] = [];

  reuseScrapDetailsRecords.forEach((record) => {
    const errorMessages: string[] = [];

    if (!record.Description?.trim()) errorMessages.push("Description");
    if (!record.MaterialCode?.trim()) errorMessages.push("Material Code");
    if (!record.MaterialId || record.MaterialId <= 0)
      errorMessages.push("Material (Invalid Description Or Code)");
    if (
      record.Quantity == null ||
      record.Quantity === "" ||
      record.Quantity < 0
    )
      errorMessages.push("Quantity (must be a positive number)");
    if (!record.UOM) errorMessages.push("UOM");
    if (!record.SAPAreaId) errorMessages.push("SAP Area");
    //if (!record.GlCode?.trim()) errorMessages.push("GL Code");
    if (!record.Memo?.trim()) errorMessages.push("Memo");

    if (errorMessages.length > 0) {
      missingFields.push(`$"Row"}: ${errorMessages.join(", ")}`);
    }
  });

  if (missingFields.length > 0) {
    showErrorMsg(
      `Please fill the following fields:\n${missingFields.join("\n")}`
    );
    return false;
  }

  return true;
};

export const validateScrapSerialDetails = (
  materialType: string | null,
  allScrapDetailsRecords: any[],
  deletedSerialNumList: any[],
  showErrorMsg: (msg: string) => void
) => {
  if (!allScrapDetailsRecords) return true; // If no records, return true (no validation needed)

  const allSerialNumbers = new Set(); // Store unique serial numbers for validation

  for (const x of allScrapDetailsRecords) {
    if (
      x.ScrapMasterDetailsAttachmentAdds != null &&
      x.ScrapMasterDetailsAttachmentAdds.length > 0
    ) {
      continue;
    }

    const ScrapDetailsId = x.ScrapDetailsId;
    const Description = x.Description;
    const quantityCount = x.Quantity;
    const serialNumCount = x.SerialNumMasterAdds?.length ?? 0;
    const deleteSerialNumCount =
      deletedSerialNumList.filter((y) => y.ScrapDetailsId === ScrapDetailsId)
        .length ?? 0;

    // Case 1: Quantity is missing, but serial numbers exist
    if (
      materialType?.toLowerCase() !== "rm" &&
      materialType?.toLowerCase() !== "sfg" &&
      (quantityCount == null || quantityCount == 0) &&
      serialNumCount > 0
    ) {
      showErrorMsg(
        `Please enter a quantity for "${Description}" since it has associated serial numbers.`
      );
      return false;
    }

    // Case 2: Quantity and serial numbers do not match
    if (quantityCount > 0 && serialNumCount > 0) {
      if (
        materialType?.toLowerCase() !== "rm" &&
        materialType?.toLowerCase() !== "sfg" &&
        quantityCount !== serialNumCount
      ) {
        showErrorMsg(
          `The quantity (${quantityCount}) for "${Description}" does not match the number of serial numbers provided (${serialNumCount}). Please adjust the quantity or update the serial numbers.`
        );
        return false;
      }
    }

    // Case 3: Deleted serial numbers cause a mismatch
    if (quantityCount > 0 && serialNumCount > 0 && deleteSerialNumCount > 0) {
      const totalCount = serialNumCount + deleteSerialNumCount;
      const remainCount = totalCount - deleteSerialNumCount;

      if (quantityCount !== remainCount) {
        showErrorMsg(
          `After removing ${deleteSerialNumCount} serial numbers, the remaining count (${remainCount}) for "${Description}" must match the quantity (${quantityCount}). Please review and correct.`
        );
        return false;
      }
    }

    // Case 4: Valid case, but check for empty or duplicate serial numbers
    if (
      materialType?.toLowerCase() !== "rm" &&
      materialType?.toLowerCase() !== "sfg" &&
      quantityCount === serialNumCount
    ) {
      const chkSerialNum = x.SerialNumMasterAdds;
      if (chkSerialNum) {
        for (const obj of chkSerialNum) {
          if (!obj.SerialNumText || obj.SerialNumText.trim() === "") {
            showErrorMsg(
              `One or more serial numbers for "${Description}" are empty. Please ensure all serial numbers are filled in.`
            );
            return false;
          }

          // Check for duplicate serial numbers
          if (allSerialNumbers.has(obj.SerialNumText.trim())) {
            showErrorMsg(
              `The serial number "${obj.SerialNumText}" in "${Description}" is duplicated. Please use unique serial numbers.`
            );
            return false;
          }

          allSerialNumbers.add(obj.SerialNumText.trim()); // Store unique serial numbers
        }
      }
      continue; // No error, proceed to the next record
    }
  }

  return true; // If all validations pass, return true
};

export const MAX_FILES = 5;
export const MAX_FILE_SIZE_MB = 10;
export const ALLOWED_FILE_TYPES = [
  "application/msword",
  "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
  "application/vnd.ms-excel",
  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
  "application/pdf",
  "application/vnd.ms-powerpoint",
  "application/vnd.openxmlformats-officedocument.presentationml.presentation",
  "image/jpeg", // Added for JPG and JPEG
  "image/png", // Added for PNG
];

export const validateUploadFile = (
  file: any,
  fileList: any[],
  displayjsx: any
) => {
  // Check if the file with the same name already exists in the fileList
  const isDuplicate = fileList.some(
    (existingFile: any) => existingFile.name === file.name
  );

  if (isDuplicate) {
    void displayjsx.showErrorMsg(
      `File with the name "${file.name}" already exists.`
    );
    return false;
  }

  // Validate the maximum file count
  if (fileList.length >= MAX_FILES) {
    void displayjsx.showErrorMsg(`Cannot upload more than ${MAX_FILES} files.`);
    return false;
  }

  // Validate file size (convert size from bytes to MB)
  const fileSizeInMB = file.size / (1024 * 1024);
  if (fileSizeInMB > MAX_FILE_SIZE_MB) {
    void displayjsx.showErrorMsg(
      `File "${file.name}" exceeds the size limit of ${MAX_FILE_SIZE_MB} MB.`
    );
    return false;
  }

  // Validate file type using `some` instead of `includes`
  const isAllowedFileType = ALLOWED_FILE_TYPES.some(
    (type) => type === file.type
  );

  if (!isAllowedFileType) {
    void displayjsx.showErrorMsg(
      `File type not supported. Allowed types are: Word, Excel, PDF, PPT, JPG, PNG, JPEG.`
    );
    return false;
  }

  return true;
};
