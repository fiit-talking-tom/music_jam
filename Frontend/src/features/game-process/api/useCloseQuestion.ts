import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export type CloseResponse = {
  gameId: string;
  cost: number;
  category: string;
  correctAnswer: string;
}

export const useCloseQuestion = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [currentResponse, setCurrentResponse] =
    useState<CloseResponse | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const closeQuestion = async (
    cost: number,
    category: string,
    correctAnswer: string,
  ) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      const response = await connection.invoke<CloseResponse>(
        "CloseResponse",
        gameId,
        cost,
        category,
        correctAnswer,
      );

      setCurrentResponse(response);
      return response;
    } catch {
      toast.error("Не удалось закрыть вопрос");
    } finally {
      setIsLoading(false);
    }
  };

  return { closeQuestion, currentResponse, isLoading };
};