import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import styles from "./HostGamePage.module.css"
import QuestionSection from "@/widgets/ProcessGame/Host/QuestionSection/QuestionSection.tsx";
import { useState } from "react";

export type SelectedCell = {
  questionId : string;
  category : string;
  cost : number;
}

const HostGamePage = () => {
  const { pack } = usePackViewContext();
  const [selectedCell, setSelectedCell] = useState<SelectedCell | null>(null);

  return (
    <div className={styles.page}>
      <div className={styles.packName}>
        <span className={styles.title}>
          {pack.name}
        </span>
      </div>
      <div className={styles.game}>
        <button className={styles.replyBtn}>
          {Array.from({ length: 8 }, (_, i) => (
            <span key={i} className={styles.label}>ОТВЕТИТЬ</span>
          ))}
        </button>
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
    </div>
  );
};

export default HostGamePage;