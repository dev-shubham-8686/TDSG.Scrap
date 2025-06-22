export interface ScrapMasterDetailsModel {
  ScrapDetailsId: number;
  ScrapId?: number | null;
  MaterialId?: number | null;
  Description?: string | null;
  MaterialCode?: string | null;
  Quantity?: string | null;
  UOM?: string | null;
  SAPAreaId?: number | null;
  GlCode?: string | null;
  ValidationStatus?: string | null;
  ValidationErrors?: string | null;
  Memo?: string | null;
  IsNew?: boolean | null;
  IsSerialValidated?: boolean | null;
  ScrapMasterDetailsAttachmentView: AppUploadFileModel[];
  SerialNumMasterView: SerialNumMasterModel[];
}

export interface ScrapMasterDetailsAttachmentModel {
  ScrapDetailsAttachmentId: number;
  ScrapDetailsId?: number | null;
  DocumentName?: string | null;
  DocumentFilePath?: string | null;
  FileBaseString?: string | null;
}

export interface ScrapMasterAttachmentModel {
  ScrapAttachmentId: number;
  ScrapId?: number | null;
  DocumentName?: string | null;
  DocumentFilePath?: string | null;
}

export interface ReUseScrapMasterDetailsModel {
  ReUseScrapDetailsId: number;
  ScrapId?: number | null;
  MaterialId?: number | null;
  Description?: string | null;
  MaterialCode?: string | null;
  Quantity?: string | null;
  UOM?: string | null;
  SAPAreaId?: number | null;
  GlCode?: string | null;
  Memo?: string | null;
  IsNew?: boolean | null;
  Is532Done?: boolean | null;
}

export interface AppUploadFileModel {
  uid: string;
  name?: string | null;
  status?: string | null;
  url?: string | null;
  fileBaseString?: string | null;
}

export interface SerialNumMasterModel {
  SerialNumId: string;
  ScrapDetailsId?: number | null;
  SerialNumText?: string | null;
  IsNew?: boolean | null;
}

export interface DeleteSerialFileModel {
  ScrapDetailsAttachmentId?: string;
}

export interface ISubmitFormState {
  IsSubmit?: boolean | null;
  IsAmendReSubmitTask?: boolean | null;
  SeqNumber?: number | null;
  SelectedUserId?: number | null;
  IsNa?: boolean | null;
}

export interface IDocValues {
  DocNumOne?: string | null;
  DocNumTwo?: string | null;
}
