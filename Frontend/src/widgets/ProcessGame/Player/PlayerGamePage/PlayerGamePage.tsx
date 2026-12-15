import styles from "./PlayerGamePage.module.css"
import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { useEffect, useState } from "react";
import { useSignalR } from "@/features/signalr-connection";
import type { AskAnswerResponse } from "@/features/game-process/api/useAskQuestion.ts";
import { useParams } from "react-router-dom";
import { useAnswer } from "@/features/game-process/api/useAnswer.ts";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import type {
  AcceptResponse,
  AnswerResponse,
  CloseQuestionResponse, RejectResponse,
} from "@/features/game-process/model/types.ts";
import Modal from "@/shared/ui/Modal/Modal.tsx";
import AnswerCardPlayer from "@/widgets/ProcessGame/Player/AnswerCardPlayer/AnswerCardPlayer.tsx";
import AnswerResultCard from "@/widgets/ProcessGame/Player/AnswerResultCard/AnswerResultCard.tsx";
import { useNavigate } from "react-router";
import QuestionInfoCard from "@/widgets/ProcessGame/QuestionInfoCard/QuestionInfoCard.tsx";

type ResultState = {
  isCorrect: boolean;
  category: string;
  cost: number;
  teamName: string | null;
  correctAnswer?: string;
  score? : number;
};

const PlayerGamePage = () => {
  const { gameId } = useParams();
  const navigate = useNavigate();
  const { selectedRoundIdx, blockedTeams } = usePackViewContext();
  const { connection } = useSignalR();
  const { data : role } = useCheckRole(gameId!);
  const { answer } = useAnswer(gameId!);

  const [question, setQuestion] = useState<AskAnswerResponse | null>(null);
  const [answering, setAnswering] = useState<AnswerResponse | null>(null);
  const [resultQuestion, setResultQuestion] = useState<ResultState | null>(null);
  const [myScore, setMyScore] = useState<number>(0);

  useEffect(() => {
    if (!connection) return;

    const handleAskAnswer = (response: AskAnswerResponse) => {
      console.log(response)
      setQuestion(response);
      console.log(question);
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
        teamName: response.teamName,
        correctAnswer: response.correctAnswer,
        score: response.score,
      });
    }

    const handleReject = (response : RejectResponse) => {
      if (response.teamId === role?.teamId) setMyScore(prev => prev + Math.min(response.score, -response.score))
      setResultQuestion({
        isCorrect: false,
        category: response.category,
        cost: response.cost,
        teamName: response.teamName,
        score: response.score,
      });
      setQuestion({ gameId : gameId!, cost: response.cost, category: response.category });
    }

    const handleSkipQuestion = (response: CloseQuestionResponse) => {
      setResultQuestion({
        isCorrect: true,
        category: response.category,
        cost: response.cost,
        correctAnswer: response.correctAnswer,
        teamName : null,
      });
      setQuestion(null);
    }

    const handleCloseGame = async () => {
      navigate("/");
    }

    connection.on("AskAnswer", handleAskAnswer);
    connection.on("Answer", handleAnswer);
    connection.on("Accept", handleAccept);
    connection.on("Reject", handleReject);
    connection.on("CloseQuestion", handleSkipQuestion);
    connection.on("CloseGame", handleCloseGame);

    return () => {
      connection.off("AskAnswer", handleAskAnswer);
      connection.off("Answer", handleAnswer);
      connection.off("Accept", handleAccept);
      connection.off("Reject", handleReject);
      connection.off("CloseQuestion", handleSkipQuestion);
      connection.off("CloseGame", handleCloseGame);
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

  return (
    <div className={styles.page}>
      {question &&
          <div className={styles.card}>
              <QuestionInfoCard {...question} />
          </div>
      }
      <div className={styles.packName}>
        <span className={styles.score}>
          Мой счёт: {myScore}
        </span>
      </div>
      <div className={styles.game}>
        <button
          className={styles.replyBtn}
          onClick={handleReply}
          disabled={question === null || isBlocked}
        >
          {[4, 3, 4].map((count, row) => (
            <span key={row} className={styles.row}>
              {Array.from({ length: count }, (_, i) => (
                <span
                  key={i}
                  className={[
                    styles.label,
                    row === 1 && i === 1 ? styles.labelAccent : "",
                    row === 2 && i > 0 ? styles.labelDesktopHidden : "",
                  ].join(" ")}
                >
                  ОТВЕТИТЬ
                </span>
              ))}
            </span>
          ))}
        </button>
        <Table/>
      </div>
      <Modal
        isOpen={!!answering}
        title="Отвечает команда"
        onClose={closeModal}
        canClose={true}
      >
        {answering && (
          <AnswerCardPlayer
            category={answering.category}
            cost={answering.cost}
            requested={answering.requested}
            statusText={role?.teamId === answering.teamId ? 'ВЫ ОТВЕЧАЕТЕ' : answering.teamName}
          />
        )}
      </Modal>
      <Modal
        isOpen={!!resultQuestion}
        onClose={closeResult}
        canClose={true}
      >
        {resultQuestion && (
          <AnswerResultCard
            isCorrect={resultQuestion.isCorrect}
            category={resultQuestion.category}
            cost={resultQuestion.cost}
            requested={answering?.requested}
            correctAnswer={resultQuestion.correctAnswer}
            teamName={resultQuestion.teamName}
            score={resultQuestion.score}
          />
        )}
      </Modal>
    </div>
  );
};

export default PlayerGamePage;