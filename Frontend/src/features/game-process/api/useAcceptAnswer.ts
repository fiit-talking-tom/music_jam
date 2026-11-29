import type { Team } from "@/entities/team/model/types";
import { useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export const useAcceptAnswer = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [currentTeam, setCurrentTeam] = useState<Team | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const acceptAnswer = async (
    cost: number,
    category: string,
    requested: string,
    correctAnswer: string,
    teamId: string,
  ) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      const team = await connection.invoke<Team>(
        "Accept",
        gameId,
        teamId,
        cost,
        category,
        requested,
        correctAnswer,
      );

      setCurrentTeam(team);
      return team;
    } catch {
      toast.error("Не удалось принять ответ");
    } finally {
      setIsLoading(false);
    }
  };

  return { acceptAnswer, currentTeam, isLoading };
};