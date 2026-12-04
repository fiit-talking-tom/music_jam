import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export type AskAnswerResponse = {
  gameId: string;
  cost: number;
  category: string;
}

export const useAskQuestion = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [currentResponse, setCurrentResponse] =
    useState<AskAnswerResponse | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const askQuestion = async (roundIdx : number, cost: number, category: string) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      const response = await connection.invoke<AskAnswerResponse>(
        "AskAnswerResponse",
        gameId,
        roundIdx,
        cost,
        category,
      );

      setCurrentResponse(response);
      return response;
    } catch {
      toast.error("Не удалось запросить ответ");
    } finally {
      setIsLoading(false);
    }
  };

  return { askQuestion, currentResponse, isLoading };
};