import type { Message } from "./Message";

export interface MessageListProps {
  messages: Message[];
  selectedMessageId: number | null;
  onSelect: (id: number) => void;
}
