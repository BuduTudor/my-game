import { MediaType } from "@/src/app/packages/models/media-type";

export interface PackageQuestionItem {
  Id: string;
  MediaType: MediaType;
  Value: string | null;
  Duration: number | null;
}
