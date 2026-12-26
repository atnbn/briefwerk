import type { CaseFile } from "./CaseFile";

export interface SuggestionResponse {
  messageId: number;
  suggestedCase: CaseFile | null;
}
