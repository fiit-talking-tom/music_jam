import { useCallback } from "react";
import { useSignalR } from "@/features/signalr-connection";

export const useConnectGame = () => {
  const { connection, state } = useSignalR();

  return useCallback(() => {
    if (state !== "connected" || !connection) return;

    void connection.send("ConnectGame");
  }, [connection, state]);
};