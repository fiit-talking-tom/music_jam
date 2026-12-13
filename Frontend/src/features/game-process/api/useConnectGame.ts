import { useCallback } from "react";
import { useSignalR } from "@/features/signalr-connection";

export const useConnectGame = () => {
  const { connection, state } = useSignalR();

  return useCallback(async () => {
    if (state !== "connected" || !connection) return;

    try {
      await connection.invoke("ConnectGame");
    } catch (error) {
      console.error("Failed to connect game:", error);
    }
  }, [connection, state]);
};