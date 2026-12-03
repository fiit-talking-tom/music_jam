import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import styles from "./HostGamePage.module.css"
import QuestionSection, { type Phase } from "@/widgets/ProcessGame/Host/QuestionSection/QuestionSection.tsx";
import { useState } from "react";
import { useAnswerEvents } from "@/features/game-process/api/useAnswerEvents.ts";
import AnswerCardHost from "@/widgets/ProcessGame/Host/AnswerCardHost/AnswerCardHost.tsx";
import { useQuestion } from "@/entities/question";
import type { AnswerResponse } from "@/features/game-process/model/types.ts";
import Modal from "@/shared/ui/Modal/Modal.tsx";
import { pauseActiveAudio, resumePausedAudio } from "@/shared/lib/audio";
import { useStartRound } from "@/features/game-process/api/useStartRound.ts";
import { useParams } from "react-router-dom";

export type SelectedCell = {
  questionId : string;
  category : string;
  cost : number;
}

const HostGamePage = () => {
  const { gameId } = useParams();
  const { pack, roundIndex, isLiveRoundView, canStartNextRound, onStartRound } = usePackViewContext();
  const [selectedCell, setSelectedCell] = useState<SelectedCell | null>(null);
  const [answering, setAnswering] = useState<AnswerResponse | null>(null);
  const [phase, setPhase] = useState<Phase>("idle");
  const { data : question } = useQuestion(selectedCell?.questionId ?? "");
  const { startRound, isLoading } = useStartRound(gameId!);

  const closeModal = () => setAnswering(null);

  useAnswerEvents({
    onAnswer: (e) => {
      pauseActiveAudio();
      setAnswering(e);
    },
  });

  const handleCellSelect = (cell: SelectedCell | null) => {
    setSelectedCell(cell);
    setPhase("idle");
  };

  const handleNextRound = async () => {
    const res = await startRound(roundIndex);
    if (res) onStartRound(res);
  };

  console.log("isLiveRoundView", isLiveRoundView)
  console.log("canStartNextRound", canStartNextRound)
  return (
    <div className={styles.page}>
      <div className={styles.packName}>
        <span className={styles.title}>
          {pack.name}
        </span>
      </div>
      <div className={styles.game}>
        <div className={styles.questionTable}>
          <div className={styles.questionSlot}>
            {selectedCell && (
              <QuestionSection
                questionId={selectedCell.questionId}
                category={selectedCell.category}
                cost={selectedCell.cost}
                phase={phase}
                onStart={() => setPhase("question")}
                onSkip={() => setPhase("answer")}
              />
            )}
          </div>
          <div className={styles.tableAndNextRound}>
            <Table onCellSelect={handleCellSelect} />
            {(!isLiveRoundView && canStartNextRound) && (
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
            roundIdx={roundIndex}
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
    </div>
  );
};

export default HostGamePage;