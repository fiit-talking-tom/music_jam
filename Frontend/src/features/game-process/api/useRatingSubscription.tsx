import { useEffect } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { useSignalR } from "@/features/signalr-connection";
import type { TeamRating } from "@/entities/team/model/types";
import { ratingKey } from "@/entities/team/api/team.queries.ts";

export const useRatingSubscription = (gameId: string) => {
  const { connection, state } = useSignalR();
  const queryClient = useQueryClient();

  useEffect(() => {
    if (!connection || state !== "connected") return;

    const onScoreEdited = ({ teamId, score: delta }: { teamId: string; score: number }) => {
      queryClient.setQueryData<TeamRating[]>(ratingKey(gameId), (old) =>
        old
          ?.map((t) => (t.teamId === teamId ? { ...t, score: t.score + delta } : t))
          .sort((a, b) => b.score - a.score),
      );
    };

    connection.on("EditScoreTeamPlus", onScoreEdited);
    return () => connection.off("EditScoreTeamPlus", onScoreEdited);
  }, [connection, state, gameId, queryClient]);
};