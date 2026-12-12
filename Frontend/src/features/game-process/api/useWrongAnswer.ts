import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";
import type { RejectResponse } from "@/features/game-process/model/types.ts";

export const useWrongAnswer = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [isLoading, setIsLoading] = useState(false);

  const wrongAnswer = async (
    teamId: string,
    roundIdx: number,
    cost: number,
    category: string,
    score : number
  ): Promise<RejectResponse | undefined> => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);
    try {
      return await connection.invoke<RejectResponse>(
        "Reject", gameId, teamId, roundIdx, cost, category, score
      );
    } catch {
      toast.error("Не удалось обработать неправильный ответ");
    } finally {
      setIsLoading(false);
    }
  };

  return { wrongAnswer, isLoading };
};