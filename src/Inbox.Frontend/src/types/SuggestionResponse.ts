import type { CaseFile } from "./CaseFile";

export interface SuggestionResponse {
  messageId: number;
  suggestCase: CaseFile | null;
}
