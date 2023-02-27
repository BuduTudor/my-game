export interface MyGamePackageDetailsInfo {
  id: string;
  name: string;
  rounds: MyGamePackageRoundDetailsInfo[];
  uploadedOn: string;
  uploadedBy: string;
  avatar: string;
}

export interface MyGamePackageRoundDetailsInfo {
  name: string;
  themes: string[];
}