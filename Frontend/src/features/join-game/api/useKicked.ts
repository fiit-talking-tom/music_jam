import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export const useKicked = () => {
  const { connection } = useSignalR();
  const navigate = useNavigate();

  useEffect(() => {
    if (!connection) return;

    const handleKicked = () => {
      toast.error("Вас выгнали из игры");
      navigate("/", { replace: true });
    };

    connection.on("Kicked", handleKicked);

    return () => {
      connection.off("Kicked", handleKicked);
    };
  }, [connection, navigate]);
};
