import { PackageQuestion } from "@/src/app/packages/models/package-question";

export interface PackageTheme {
  Id: string;
  Name: string;
  Comments: string | null;
  Questions: PackageQuestion[];
}
