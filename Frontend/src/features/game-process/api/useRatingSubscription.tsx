import { useEffect } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { useSignalR } from "@/features/signalr-connection";

type RatingUpdate = {
  teamId: string;
  score: number;
};

export const useRatingSubscription = (
  gameId: string,
  onRatingUpdate: (update: RatingUpdate) => void
) => {
  const { connection, state } = useSignalR();
  const queryClient = useQueryClient();

  useEffect(() => {
    if (!connection || state !== "connected") return;

    const onScoreEdited = (update: RatingUpdate) => {
      onRatingUpdate(update);
    };

    connection.on("EditScoreTeamPlus", onScoreEdited);
    return () => connection.off("EditScoreTeamPlus", onScoreEdited);
  }, [connection, state, gameId, queryClient]);
};