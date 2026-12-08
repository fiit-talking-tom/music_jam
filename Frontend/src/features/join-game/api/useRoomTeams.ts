import { useHubEvent } from "@/features/signalr-connection";
import type { Team } from "@/entities/team";
import { useEffect, useState } from "react";

export const useRoomTeams = (gameId? : string) => {
  const [teams, setTeams] = useState<Team[]>([]);
  const [isReady, setIsReady] = useState(false);

  useEffect(() => setTeams([]), [gameId]);

  useHubEvent<Team[]>("RoomState", (state) => {
    setTeams(state);
    setIsReady(true);
  });

  useHubEvent<Team>("TeamJoined", (team) => {
    setTeams((prev) => {
      if (prev.some((t) => t.teamId === team.teamId)) {
        return prev;
      }

      return [...prev, team];
    });
  });

  useHubEvent<Team["teamId"]>("TeamLeft", (teamId) => {
    setTeams((prev) =>
      prev.filter((team) => team.teamId !== teamId)
    );
  });

  return { teams, isReady };
};