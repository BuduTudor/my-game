import { PackageTheme } from "@/src/app/packages/models/package-theme";

export interface PackageRound {
  Id: string;
  Name: string;
  Themes: PackageTheme[];
  IsFinal: boolean;
}
