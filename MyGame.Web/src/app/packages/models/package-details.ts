export interface PackageDetails {
  id: string;
  name: string;
  rounds: PackageDetailsRoundInfo[];
  uploadedOn: string;
  uploadedBy: string;
  avatar: string;
}

export interface PackageDetailsRoundInfo {
  name: string;
  themes: string[];
}
