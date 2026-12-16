import type { Team } from "@/entities/team/model/types";
import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export const useEditScore = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [currentTeam, setCurrentTeam] = useState<Team | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const editScore = async (teamId: string, score: number) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      const team = await connection.invoke<Team>(
        "EditScoreTeamPlus",
        gameId,
        teamId,
        score,
      );

      setCurrentTeam(team);
      return team;
    } catch {
      toast.error("Не удалось изменить количество баллов");
    } finally {
      setIsLoading(false);
    }
  };

  return { editScore, currentTeam, isLoading };
};