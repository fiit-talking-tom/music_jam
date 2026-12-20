import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";
import type { ReleaseAnswerResponse } from "@/features/game-process/model/types.ts";

export const useReleaseQuestion = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [isLoading, setIsLoading] = useState(false);

  const releaseQuestion = async (
    roundIdx: number,
    cost: number,
    category: string,
  ): Promise<ReleaseAnswerResponse | undefined> => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);
    try {
      return await connection.invoke<ReleaseAnswerResponse>(
        "ReleaseAnswer", gameId, roundIdx, cost, category
      );
    } catch {
      toast.error("Не удалось принять ответ");
    } finally {
      setIsLoading(false);
    }
  };

  return { releaseQuestion, isLoading };
};