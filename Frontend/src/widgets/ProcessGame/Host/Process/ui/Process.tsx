import styles from "./Process.module.css"
import QuestionSection, { type Phase } from "@/widgets/ProcessGame/Host/QuestionSection/QuestionSection.tsx";
import { useState } from "react";
import { useAnswerEvents } from "@/features/game-process/api/useAnswerEvents.ts";
import { useParams } from "react-router-dom";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import type { AnswerResponse } from "@/features/game-process/model/types.ts";
import { useQuestion } from "@/entities/question";
import { useStartRound } from "@/features/game-process/api/useStartRound.ts";
import { pauseActiveAudio, resumePausedAudio } from "@/shared/lib/audio";
import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import Modal from "@/shared/ui/Modal/Modal.tsx";
import AnswerCardHost from "@/widgets/ProcessGame/Host/AnswerCardHost/AnswerCardHost.tsx";
import { useCloseGame } from "@/features/game-process/api/useCloseGame.ts";
import { useNavigate } from "react-router";
import { ConfirmDialog } from "@/shared/ui/ConfirmDialog/ConfirmDialog.tsx";

export type SelectedCell = {
  questionId : string;
  category : string;
  cost : number;
}

const Process = () => {
  const { gameId } = useParams();
  const navigate = useNavigate();
  const { selectedRoundIdx, allRounds, playedRounds, isLiveRoundView, isSelectedRoundPlayed, onStartRound } = usePackViewContext();
  const [selectedCell, setSelectedCell] = useState<SelectedCell | null>(null);
  const [answering, setAnswering] = useState<AnswerResponse | null>(null);
  const [phase, setPhase] = useState<Phase>("idle");
  const { data : question } = useQuestion(selectedCell?.questionId ?? "");
  const { startRound, isLoading } = useStartRound(gameId!);
  const { closeGame } = useCloseGame(gameId!);

  const [isCloseDialogOpen, setIsCloseDialogOpen] = useState(false);
  const [isClosing, setIsClosing] = useState(false);

  const closeModal = () => setAnswering(null);

  useAnswerEvents({
    onAnswer: (e) => {
      pauseActiveAudio();
      setAnswering(e);
    },
    onCloseGame: async () => {
      navigate("/");
    }
  });

  const handleCellSelect = (cell: SelectedCell | null, status : boolean) => {
    setSelectedCell(cell);
    setPhase(status ? "closed" : "idle");
  };

  const nextRound = isLiveRoundView
    ? allRounds.findIndex((_, i) => !playedRounds.includes(i))
    : selectedRoundIdx;

  const handleNextRound = async () => {
    const res = await startRound(nextRound);
    if (res) onStartRound(res);
  };

  const handleCloseGame = async () => {
    setIsClosing(true);
    try {
      const res = await closeGame();
      if (res) navigate("/");
    } finally {
      setIsClosing(false);
      setIsCloseDialogOpen(false);
    }
  };

  const canStartRound = isLiveRoundView
    ? nextRound !== -1
    : !isSelectedRoundPlayed;

  return (
    <>
      <div className={styles.game}>
        <div className={styles.questionTable}>
          <div className={styles.questionSlot}>
            {selectedCell
              ? (
                <QuestionSection
                  questionId={selectedCell.questionId}
                  category={selectedCell.category}
                  cost={selectedCell.cost}
                  phase={phase}
                  onStart={() => setPhase("question")}
                  onSkip={() => setPhase("answer")}
                  onClose={() => setPhase("closed")}
                />
              )
              : (
                <h1 className={styles.notQuestion}>
                  Ни один вопрос не выбран
                </h1>
              )
            }
          </div>
          <div className={styles.tableAndNextRound}>
            <Table onCellSelect={handleCellSelect} />
            <div className={styles.spacer} />
            <div className={styles.gameOptions}>
              {canStartRound && (
                <div className={styles.wrapper}>
                  <button
                    type="button"
                    className={styles.nextRound}
                    onClick={handleNextRound}
                    disabled={isLoading}
                  >
                  <span className={styles.content}>
                    {!isLiveRoundView ? "Начать этот раунд" : "Начать следующий раунд" }
                  </span>
                  </button>
                </div>
              )}
              <div className={styles.finish}>
                <button
                  type="button"
                  className={styles.closeGame}
                  onClick={() => setIsCloseDialogOpen(true)}
                >
                <span className={styles.content}>
                  Завершить игру
                </span>
                </button>
              </div>
              <ConfirmDialog
                open={isCloseDialogOpen}
                title="Завершить игру?"
                description="Игра закончится для всех участников. Это действие нельзя отменить."
                confirmText="Завершить"
                isLoading={isClosing}
                onConfirm={handleCloseGame}
                onCancel={() => setIsCloseDialogOpen(false)}
              />
            </div>
          </div>
        </div>
      </div>
      <Modal
        isOpen={!!answering}
        onClose={closeModal}
        canClose={false}
      >
        {answering && (
          <AnswerCardHost
            roundIdx={selectedRoundIdx}
            teamId={answering.teamId}
            teamName={answering.teamName}
            category={answering.category}
            cost={answering.cost}
            requested={answering.requested}
            correctAnswer={question!.correctAnswer}
            onAccepted={() => {
              closeModal();
              setPhase("answer");
            }}
            onRejected={() => {
              closeModal();
              resumePausedAudio();
            }}
          />
        )}
      </Modal>
    </>
  )
};

export default Process;