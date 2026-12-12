import { useEffect, useRef } from "react";
import { useSignalR } from "@/features/signalr-connection";
import type {
  AcceptResponse,
  AnswerResponse,
  CloseGameResponse,
  RejectResponse
} from "@/features/game-process/model/types.ts";

export type AnswerHandlers = {
  onAnswer?: (answer : AnswerResponse) => void;
  onAccept?: (response: AcceptResponse) => void;
  onReject?: (response: RejectResponse) => void;
  onCloseGame?: (response: CloseGameResponse) => void;
};

export const useAnswerEvents = (handlers: AnswerHandlers) => {
  const { connection, state } = useSignalR();

  const handlersRef = useRef(handlers);

  useEffect(() => {
    handlersRef.current = handlers;
  });

  useEffect(() => {
    if (state !== "connected" || !connection) return;

    const onAnswer = (response: AnswerResponse) =>
      handlersRef.current.onAnswer?.(response);
    const onAccept = (response: AcceptResponse) => handlersRef.current.onAccept?.(response);
    const onReject = (response: RejectResponse) => handlersRef.current.onReject?.(response);

    connection.on("Answer", onAnswer);
    connection.on("Accept", onAccept);
    connection.on("Reject", onReject);

    return () => {
      connection.off("Answer", onAnswer);
      connection.off("Accept", onAccept);
      connection.off("Reject", onReject);
    };
  }, [connection, state]);
};