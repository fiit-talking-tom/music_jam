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

export type SelectedCell = {
  questionId : string;
  category : string;
  cost : number;
}

const Process = () => {
  const { gameId } = useParams();
  const navigate = useNavigate();
  const { selectedRoundIdx, isLiveRoundView, canStartNextRound, canCloseGame, isSelectedRoundPlayed, onStartRound } = usePackViewContext();
  const [selectedCell, setSelectedCell] = useState<SelectedCell | null>(null);
  const [answering, setAnswering] = useState<AnswerResponse | null>(null);
  const [phase, setPhase] = useState<Phase>("idle");
  const { data : question } = useQuestion(selectedCell?.questionId ?? "");
  const { startRound, isLoading } = useStartRound(gameId!);
  const { closeGame } = useCloseGame(gameId!);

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

  const handleCellSelect = (cell: SelectedCell | null) => {
    setSelectedCell(cell);
    setPhase("idle");
  };

  const handleNextRound = async () => {
    const res = await startRound(selectedRoundIdx);
    if (res) onStartRound(res);
  };

  const handleCloseGame = async () => {
    console.log("Зашел в выход из игры")
    const res = await closeGame();
    if (res) navigate("/");
  }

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
            {(!isLiveRoundView && canStartNextRound && !isSelectedRoundPlayed) && (
              <div className={styles.wrapper}>
                <button
                  type="button"
                  className={styles.nextRound}
                  onClick={handleNextRound}
                  disabled={isLoading}
                >
                  <span className={styles.content}>
                    Начать этот раунд
                  </span>
                </button>
              </div>
            )}
            {(canCloseGame && canStartNextRound) && (
              <div className={styles.wrapper}>
                <button
                  type="button"
                  className={styles.closeGame}
                  onClick={handleCloseGame}
                >
                  <span className={styles.content}>
                    Завершить игру
                  </span>
                </button>
              </div>
            )}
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