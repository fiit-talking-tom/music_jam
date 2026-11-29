
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export const useStartRound = (gameId: string) => {
  const { connection, state } = useSignalR();
  const navigate = useNavigate();

  const [currentRoundIdx, setCurrentRoundIdx] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const handleRoundStarted = (nextRoundIdx: number) => {
    if (nextRoundIdx === 0) {
      navigate("/playing");
      return;
    }

    setCurrentRoundIdx(nextRoundIdx);
  };

  useEffect(() => {
    if (state !== "connected" || !connection) return;

    const handleStartRound = (nextRoundIdx: number) => {
      handleRoundStarted(nextRoundIdx);
    };

    connection.on("StartRound", handleStartRound);

    return () => {
      connection.off("StartRound", handleStartRound);
    };
  }, [connection, state]);

  const startRound = async (nextRoundIdx: number) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      await connection.invoke(
        "StartRound",
        gameId,
        nextRoundIdx,
      );

      handleRoundStarted(nextRoundIdx);

    } catch {
      toast.error("Не удалось начать новый тур");
    } finally {
      setIsLoading(false);
    }
  };

  return { startRound, currentRoundIdx, isLoading };
};
