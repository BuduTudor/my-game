import { PackageQuestionType } from "@/src/app/packages/models/package-question-type";
import { PackageAnswerType } from "@/src/app/packages/models/package-answer-type";
import { QuestionSelectionMode } from "@/src/app/packages/models/question-selection-mode";
import { PackageAnswerOption } from "@/src/app/packages/models/package-answer-option";
import { QuestionPriceNumberSet } from "@/src/app/packages/models/question-price-number-set";
import { QuestionRightAnswerSource } from "@/src/app/packages/models/question-right-answer-source";
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";

export interface PackageQuestion {
  Id: string;
  QuestionType: PackageQuestionType;
  AnswerType: PackageAnswerType;
  AnswerDeviation: number | null;
  SelectionMode: QuestionSelectionMode;
  AnswerOptions: PackageAnswerOption[];
  DisplayPrice: number;
  PriceNumberSet: QuestionPriceNumberSet;
  Theme: string | null;
  Comments: string | null;
  QuestionItems: PackageQuestionItem[];
  AnswerItems: PackageQuestionItem[];
  RightAnswerSource: QuestionRightAnswerSource;
  RightAnswer: string | null;
}
