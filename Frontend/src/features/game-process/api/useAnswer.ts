import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export const useAnswer = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [isLoading, setIsLoading] = useState(false);

  const answer = async (
    teamId: string,
    roundIdx : number,
    cost: number,
    category: string,
  ): Promise<boolean> => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return false;
    }

    setIsLoading(true);

    try {
      await connection.invoke("Answer", gameId, teamId, roundIdx, cost, category);
      return true;
    } catch {
      toast.error("Не удалось отправить ответ");
      return false;
    } finally {
      setIsLoading(false);
    }
  };

  return { answer, isLoading };
};