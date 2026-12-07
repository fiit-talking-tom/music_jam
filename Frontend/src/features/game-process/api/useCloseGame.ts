import { useSignalR } from "@/features/signalr-connection";
import { useState } from "react";
import type { CloseGameResponse, CloseQuestionResponse } from "@/features/game-process/model/types.ts";
import toast from "react-hot-toast";

export const useCloseGame = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [isLoading, setIsLoading] = useState(false);
  const [currentResponse, setCurrentResponse] =
    useState<CloseGameResponse | null>(null);

  const closeGame = async () => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }
    console.log("Ещё ниже зашел");
    setIsLoading(true);

    try {
      const response = await connection.invoke<CloseQuestionResponse>(
        "CloseGame",
        gameId
      );

      setCurrentResponse(response);
      return response;
    } catch {
      toast.error("Не удалось завершить игру");
    } finally {
      setIsLoading(false);
    }
  }

  return { closeGame, currentResponse, isLoading };
}