import { useNavigate } from "react-router";
import { useSignalR } from "@/features/signalr-connection";
import { useEffect, useState } from "react";
import type { StartRoundResponse } from "@/features/game-process/model/types.ts";

export const useRoundStartedListener = (gameId: string) => {
  const { connection, state } = useSignalR();
  const navigate = useNavigate();
  const [currentRoundIdx, setCurrentRoundIdx] = useState<number | null>(null);

  useEffect(() => {
    if (state !== "connected" || !connection) return;

    const handler = (response: StartRoundResponse) => {
      if (response.roundIdx === 0) {
        navigate(`/games/${gameId}/playing`);
        return;
      }
      setCurrentRoundIdx(response.roundIdx);
    };

    connection.on("StartRound", handler);
    return () => connection.off("StartRound", handler);
  }, [connection, state, gameId, navigate]);

  return { currentRoundIdx };
};