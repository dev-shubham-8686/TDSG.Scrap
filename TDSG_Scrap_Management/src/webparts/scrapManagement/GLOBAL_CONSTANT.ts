//Process Status
export const ProcessStatus = [
  "approved",
  "auto approved",
  "rejected",
  "in progress",
  "not started",
] as const;

export const StatusColors = {
  success: "green",
  warning: "#E67E22",
  error: "red",
  info: "blue",
  default: "black",
  na: "Gray",
};

export const EXCEL_DATE_FORMAT = "YYYY-MM-DD";

export const DATE_TIME_FORMAT = "DD-MM-YYYY HH:mm:ss";

export const MY_DATE_TIME_FORMAT = "dd-MM-yyyy HH:mm:ss";

export const REQUEST_STATUS = {
  InReview: "InReview",
  UnderAmendment: "UnderAmendment",
  Cancelled: "Cancelled",
  Draft: "Draft",
  Submit: "Submit",
  Revised: "Revised",
  Reviewed: "Reviewed",
  Completed: "Completed",
  Closed: "Closed",
  Skipped: "Skipped",
  Pending: "Pending",
  AutoApproved: "AutoApproved",
  Approved: "Approved",
  Rejected: "Rejected",
  UnderReview: "UnderReview",
  ReviewDeclined: "ReviewDeclined",
  Submitted: "Submitted",
  InProcess: "InProcess",
  UnderApproval: "UnderApproval",
};

export const STATUS_COLOUR_CLASS: { [key: string]: string } = {
  InReview: "in-review",
  UnderReview: "under-review",
  UnderAmendment: "under-amendment",
  ReviewDeclined: "review-declined",
  Draft: "draft",
  Approved: "approved",
  Rejected: "rejected",
  Pending: "pending",
  Completed: "completed",
  Closed: "closed",
  Skipped: "pending",
  AutoApproved: "approved",
  Cancelled: "rejected",
  Revised: "pending",
  Submitted: "submitted",
  InProcess: "in-process",
  UnderApproval: "under-approval",
  Reviewed: "reviewed",
};

export const DOCUMENT_LIBRARIES = {
  Scrap_Doc_Dir: "ScrapDocs",
  Scrap_Doc_Dir_PreFix: "scrap_dir_",
  Scrap_MasterAttchment: "MasterAttachments",
  Scrap_Details_SerialNumAttachment: "SerialNumAttachments",
};

export const WORKFLOW_STEPS = {
  First_QCNA: 1,
  Second_HOD: 2,
  Third_DHEAD: 3,
  Fourth_IG: 4,
};

export const EXCEL_EXPORT_TYPES = {
  First_MyRequests: "1",
  Second_Approvals: "2",
  Third_AllRequests: "3",
};

//export const WEB_URL = "https://synopsandbox.sharepoint.com/sites/e-app-stage";
export const WEB_URL = "https://tdsgj.sharepoint.com/sites/e-app-stage";
//export const WEB_URL = "https://tdsgj.sharepoint.com/sites/TDSGe-ApplictionQA";
//export const WEB_URL = "https://tdsgj.sharepoint.com/sites/e-app";

//export const SERVICE_URL = "https://localhost:7010/";
export const SERVICE_URL = "https://tdsg-scrap-stage.tdsgj.co.in/";
//export const SERVICE_URL = "https://tdsg-scrap-qa.tdsgj.co.in/";
//export const SERVICE_URL = "https://tdsg-scrap.tdsgj.co.in/";

export const DATE_FORMAT = "DD-MM-YYYY";

export const API_DATE_FORMAT = "YYYY-MM-DD";

export const CRYPTO_PASSWORD = "~wdDf:i<@Xw0Jf|";

export const CRYPTO_SALT = "C9zp/)hxvLI2";

export const CRYPTO_IV = "09a2b3c8d5e6f741";

export const AUTH_TOKEN = "AUTH_TOKEN";
