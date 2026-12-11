import { MediaType } from "@/src/app/packages/models/media-type";

export interface PackageQuestionItem {
  MediaType: MediaType;
  Value: string | null;
  Duration: number | null;
}
