import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { useEffect, useRef, useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import { useParams } from "react-router-dom";
import { useAnswer } from "@/features/game-process/api/useAnswer.ts";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import type {
  AskAnswerResponse,
  AcceptResponse,
  AnswerResponse,
  RejectResponse,
  ReleaseAnswerResponse,
} from "@/features/game-process/model/types.ts";
import { useNavigate } from "react-router";

type ResultState = {
  isCorrect: boolean;
  category: string;
  cost: number;
  teamId: string | null;
  teamName: string | null;
  correctAnswer?: string;
  score? : number;
};

type QuestionInfo = {
  gameId: string;
  cost: number;
  category: string;
}

export const usePlayerGame = () => {
  const { gameId } = useParams();
  const navigate = useNavigate();
  const { selectedRoundIdx, blockedTeams } = usePackViewContext();
  const { connection } = useSignalR();
  const { data : role } = useCheckRole(gameId!);
  const { answer } = useAnswer(gameId!);

  const [question, setQuestion] = useState<QuestionInfo | null>(null);
  const [answering, setAnswering] = useState<AnswerResponse | null>(null);
  const [resultQuestion, setResultQuestion] = useState<ResultState | null>(null);
  const [myScore, setMyScore] = useState<number>(0);

  const answeringRef = useRef<AnswerResponse | null>(null);
  answeringRef.current = answering;

  useEffect(() => {
    if (!connection) return;

    const handleAskAnswer = (response: AskAnswerResponse) => {
      setQuestion(response);
    };

    const handleAnswer = (response: AnswerResponse) => {
      setAnswering(response);
      setQuestion(null);
    };

    const handleAccept = (response: AcceptResponse) => {
      if (response.teamId === role?.teamId) setMyScore(prev => prev + response.score)

      setResultQuestion({
        isCorrect: true,
        category: response.category,
        cost: response.cost,
        teamId: response.teamId,
        teamName: response.teamName,
        correctAnswer: response.correctAnswer,
        score: response.score,
      });
    }

    const handleReject = (response : RejectResponse) => {
      const isMyTeam = response.teamId === role?.teamId;

      if (isMyTeam) {
        setMyScore(prev => prev + Math.min(response.score, -response.score));
        setResultQuestion({
          isCorrect: false,
          category: response.category,
          cost: response.cost,
          teamId: response.teamId,
          teamName: response.teamName,
          score: response.score,
        });
      }

      setAnswering(null);
      setQuestion({ gameId: gameId!, cost: response.cost, category: response.category });
    }

    const handleOpenAnswer = (response: ReleaseAnswerResponse) => {
      setResultQuestion({
        isCorrect: true,
        category: response.category,
        cost: response.cost,
        correctAnswer: response.correctAnswer,
        teamId: null,
        teamName : null,
      });
      setQuestion(null);
      setAnswering(null);
    }

    const handleCloseQuestion = () => {
      setQuestion(null);
      setAnswering(null);
      setResultQuestion(null);
    }

    const handleCloseGame = async () => {
      navigate("/");
    }

    connection.on("AskQuestion", handleAskAnswer);
    connection.on("Answer", handleAnswer);
    connection.on("Accept", handleAccept);
    connection.on("Reject", handleReject);
    connection.on("CloseQuestion", handleCloseQuestion);
    connection.on("ReleaseAnswer", handleOpenAnswer);
    connection.on("CloseGame", handleCloseGame);

    return () => {
      connection.off("AskQuestion", handleAskAnswer);
      connection.off("Answer", handleAnswer);
      connection.off("Accept", handleAccept);
      connection.off("Reject", handleReject);
      connection.off("CloseQuestion", handleCloseQuestion);
      connection.off("CloseGame", handleCloseGame);
      connection.off("ReleaseAnswer", handleOpenAnswer);
    };
  }, [connection]);

  const closeModal = () => setAnswering(null);

  const closeResult = () => {
    setResultQuestion(null);
    setAnswering(null);
  };

  const isBlocked = !!role?.teamId && blockedTeams.includes(role.teamId);

  const handleReply = async () => {
    if (!question || isBlocked) return;
    await answer(role!.teamId!, selectedRoundIdx, question.cost, question.category);
    setQuestion(null);
  };

  return {
    role,
    myScore,
    question,
    answering,
    resultQuestion,
    isBlocked,
    handleReply,
    closeModal,
    closeResult,
  };
};