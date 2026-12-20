import type { MessageListProps } from "../types/MessageListProps";

export function MessageList({messages, selectedMessageId, onSelect}: MessageListProps) {
  return <ul>{messages.map(message =>
    <li key={message.id}>
      <button aria-pressed={selectedMessageId === message.id} onClick={() => onSelect(message.id)}>
        <strong>Nachricht #{message.id}</strong>
        <span className={message.caseNumber ? "badge assigned" : "badge"}>
          {message.caseNumber ? "Zugeordnet · " + message.caseNumber : "Offen"}
        </span>
        <span>{message.text}</span>
      </button>
    </li>
  )}</ul>;
}
