import { useEffect, useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import toast from "react-hot-toast";

export type AnswerEvent =
  | {
      type: "answer";
      teamId: string;
      cost: number;
      category: string;
      requested: string;
    }
  | {
      type: "accept";
      cost: number;
      category: string;
      requested: string;
      correctAnswer: string;
    }
  | {
      type: "reject";
      teamId: string;
    };

export const useAnswer = (gameId: string) => {
  const { connection, state } = useSignalR();
  const [answerEvent, setAnswerEvent] = useState<AnswerEvent | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    if (state !== "connected" || !connection) return;

    const handleAnswer = (
      teamId: string,
      cost: number,
      category: string,
      requested: string,
    ) => {
      setAnswerEvent({ type: "answer", teamId, cost, category, requested });
    };

    const handleAccept = (
      cost: number,
      category: string,
      requested: string,
      correctAnswer: string,
    ) => {
      setAnswerEvent({
        type: "accept",
        cost,
        category,
        requested,
        correctAnswer,
      });
    };

    const handleReject = (teamId: string) => {
      setAnswerEvent({ type: "reject", teamId });
    };

    connection.on("Answer", handleAnswer);
    connection.on("Accept", handleAccept);
    connection.on("Reject", handleReject);

    return () => {
      connection.off("Answer", handleAnswer);
      connection.off("Accept", handleAccept);
      connection.off("Reject", handleReject);
    };
  }, [connection, state]);

  const answer = async (
    teamId: string,
    cost: number,
    category: string,
    requested: string,
  ) => {
    if (state !== "connected" || !connection) {
      toast.error("Нет подключения к серверу");
      return;
    }

    setIsLoading(true);

    try {
      return await connection.invoke(
        "Answer",
        gameId,
        teamId,
        cost,
        category,
        requested,
      );
    } catch {
      toast.error("Не удалось отправить ответ");
    } finally {
      setIsLoading(false);
    }
  };

  return { answer, answerEvent, setAnswerEvent, isLoading };
};