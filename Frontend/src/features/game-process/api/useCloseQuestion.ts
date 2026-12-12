import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";
import type { CloseQuestionResponse } from "@/features/game-process/model/types.ts";

export const useCloseQuestion = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [currentResponse, setCurrentResponse] =
    useState<CloseQuestionResponse | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const closeQuestion = async (
    roundIdx : number,
    cost: number,
    category: string,
  ) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      const response = await connection.invoke<CloseQuestionResponse>(
        "CloseQuestion",
        gameId,
        roundIdx,
        cost,
        category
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