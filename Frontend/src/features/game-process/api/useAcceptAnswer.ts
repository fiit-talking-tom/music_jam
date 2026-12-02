import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";
import type { AcceptResponse } from "@/features/game-process/model/types.ts";

export const useAcceptAnswer = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [isLoading, setIsLoading] = useState(false);

  const acceptAnswer = async (
    teamId: string,
    roundIdx: number,
    cost: number,
    category: string,
    score: number
  ): Promise<AcceptResponse | undefined> => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);
    try {
      return await connection.invoke<AcceptResponse>(
        "Accept", gameId, teamId, roundIdx, cost, category, score
      );
    } catch {
      toast.error("Не удалось принять ответ");
    } finally {
      setIsLoading(false);
    }
  };

  return { acceptAnswer, isLoading };
};