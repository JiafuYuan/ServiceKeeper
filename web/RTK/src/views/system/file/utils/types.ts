// 虽然字段很少 但是抽离出来 后续有扩展字段需求就很方便了

interface FormItemProps {
  id?: string;
  file?: any;
  /** 文件名称 */
  fileName: string;
  fileType: string;
  fileSize: string | number;
  fileExtension: string;
  fileGuidName: string;
  version?: string;
  tag: string;
  remark: string;
  isActive: boolean;
  isAuthorization: boolean;
}
interface FormProps {
  formInline: FormItemProps;
}

export type { FormItemProps, FormProps };
