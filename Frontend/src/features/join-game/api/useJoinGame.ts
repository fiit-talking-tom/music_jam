import type { Team } from "@/entities/team/model/types";
import { useEffect, useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import type { Role } from "@/features/auth";
import toast from "react-hot-toast";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";

export const useJoinRoom = (
  gameId: string,
  role: Role,
  teamName: string | null,
) => {
  const { connection, state } = useSignalR();
  const [currentTeam, setCurrentTeam] = useState<Team | null>(null);
  const [isJoined, setIsJoined] = useState(false);

  useEffect(() => {
    if (state !== "connected" || !connection) return;
    if (role === "player" && !teamName) return;

    connection
      .invoke<Team | null>("JoinGame", gameId, role, teamName)
      .then((team) => {
        setCurrentTeam(team);
        setIsJoined(true);
      })
      .catch((e) => toast.error(getErrorMessage(e)));

    return () => {
      if (currentTeam) {
        connection.invoke("LeaveTeam", gameId, currentTeam.teamId).catch(() => {});
      }
    };
  }, [connection, state, gameId, teamName, role]);

  return { currentTeam, isJoined };
};