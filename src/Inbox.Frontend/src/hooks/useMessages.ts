import { useState, useEffect } from "react";
import { getMessages } from "../services/messageService";
import { type Message } from "../types/Message";

export function useMessages() {
  const [messages, setMessages] = useState<Message[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function load() {
      setLoading(true);
      try {
        const data = await getMessages();
        setMessages(data);
      } catch (error) {
        if (error instanceof Error) {
          setError(error.message);
        } else {
          setError("Ein unbekannter Fehler ist aufgetreten.");
        }
      } finally {
        setLoading(false);
      }
    }
    load();
  }, []);

  return { messages, loading, error };
}
