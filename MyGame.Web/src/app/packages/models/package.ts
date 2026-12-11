import { PackageRound } from "@/src/app/packages/models/package-round";

export interface Package {
  Id: string;
  Name: string;
  Rounds: PackageRound[];
}
