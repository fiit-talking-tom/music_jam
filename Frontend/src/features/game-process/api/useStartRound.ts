import toast from "react-hot-toast";
import type { StartRoundResponse } from "@/features/game-process/model/types.ts";
import { useState } from "react";
import { useNavigate } from "react-router";
import { useSignalR } from "@/features/signalr-connection";

export const useStartRound = (gameId: string) => {
  const { connection, state } = useSignalR();
  const navigate = useNavigate();
  const [currentRoundIdx, setCurrentRoundIdx] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const startRound = async (nextRoundIdx: number) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return null;
    }

    setIsLoading(true);
    try {
      const response = await connection.invoke<StartRoundResponse>(
        "StartRound",
        gameId,
        nextRoundIdx,
      );

      if (response.roundIdx === 0) {
        navigate(`/games/${gameId}/playing`);
      } else {
        setCurrentRoundIdx(response.roundIdx);
      }

      return response;
    } catch (e) {
      toast.error("Не удалось начать новый тур");
      return null;
    } finally {
      setIsLoading(false);
    }
  };

  return { startRound, currentRoundIdx, isLoading };
};