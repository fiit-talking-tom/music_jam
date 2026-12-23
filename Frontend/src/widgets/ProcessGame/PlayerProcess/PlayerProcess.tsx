import styles from "./PlayerProcess.module.css";
import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import ReplyButton from "@/widgets/ProcessGame/ReplyButton/ReplyButton.tsx";
import { usePlayerGame } from "@/features/game-process/api/usePlayerGame.ts";
import Modal from "@/shared/ui/Modal/Modal.tsx";
import AnswerCardPlayer from "@/widgets/ProcessGame/Player/AnswerCardPlayer/AnswerCardPlayer.tsx";
import AnswerResultCard from "@/widgets/ProcessGame/Player/AnswerResultCard/AnswerResultCard.tsx";

const PlayerProcess = () => {
  const {
    role,
    question,
    answering,
    resultQuestion,
    isBlocked,
    handleReply,
    closeModal,
    closeResult,
  } = usePlayerGame();

  const isMyTeamAnswered = role?.teamId === resultQuestion?.teamId;

  const showResultModal =
    !!resultQuestion && (resultQuestion.isCorrect || isMyTeamAnswered);

  return (
    <>
      <div className={styles.game}>
        <ReplyButton disabled={question === null || isBlocked} onClick={handleReply} />
        <Table />
      </div>

      <Modal
        isOpen={!!answering}
        title="Отвечает команда"
        onClose={closeModal}
        canClose={false}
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
        isOpen={showResultModal}
        onClose={closeResult}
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
    </>
  );
};

export default PlayerProcess;