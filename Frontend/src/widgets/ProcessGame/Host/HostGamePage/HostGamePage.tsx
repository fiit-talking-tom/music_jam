import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import styles from "./HostGamePage.module.css"
import QuestionSection from "@/widgets/ProcessGame/Host/QuestionSection/QuestionSection.tsx";
import { useState } from "react";
import { useAnswerEvents } from "@/features/game-process/api/useAnswerEvents.ts";
import AnswerCardHost from "@/widgets/ProcessGame/Host/AnswerCardHost/AnswerCardHost.tsx";
import { useQuestion } from "@/entities/question";
import type { AnswerResponse } from "@/features/game-process/model/types.ts";
import Modal from "@/shared/ui/Modal/Modal.tsx";

export type SelectedCell = {
  questionId : string;
  category : string;
  cost : number;
}

const HostGamePage = () => {
  const { pack, roundIndex } = usePackViewContext();
  const [selectedCell, setSelectedCell] = useState<SelectedCell | null>(null);
  const [answering, setAnswering] = useState<AnswerResponse | null>(null);
  const { data : question } = useQuestion(selectedCell?.questionId ?? "");

  const closeModal = () => setAnswering(null);

  useAnswerEvents({
    onAnswer: (e) => setAnswering(e),
  });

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
              />
            )}
          </div>
          <Table onCellSelect={setSelectedCell} />
        </div>
      </div>
      <Modal
        isOpen={!!answering}
        // title="Проверка ответа"
        onClose={closeModal}
        canClose={true}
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
              setSelectedCell(null);
            }}
            onRejected={closeModal}
          />
        )}
      </Modal>
    </div>
  );
};

export default HostGamePage;