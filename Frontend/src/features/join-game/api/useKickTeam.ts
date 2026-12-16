import { useCallback, useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export const useKickTeam = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [isKicking, setIsKicking] = useState(false);

  const kickTeam = useCallback(async (teamId: string): Promise<boolean> => {
    if (state !== "connected" || !connection) return false;

    setIsKicking(true);
    try {
      await connection.invoke("KickTeam", gameId, teamId);
      return true;
    } catch (error) {
      console.error(error);
      toast.error("Не удалось удалить команду");
      return false;
    } finally {
      setIsKicking(false);
    }
  }, [connection, state, gameId]);

  return { kickTeam, isKicking };
};
