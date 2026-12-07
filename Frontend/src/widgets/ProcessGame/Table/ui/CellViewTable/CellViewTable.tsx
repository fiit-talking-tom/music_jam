import style from "./CellViewTable.module.css"
import clsx from "clsx";
import type { CellView } from "@/widgets/ProcessGame/Table/modal/types.ts";

type CellViewProps = {
  cell : CellView | null;
  onSelect?: () => void;
}

const CellViewTable = ({ cell, onSelect } : CellViewProps) => {
  const isFilled = !!cell?.questionId;
  const answer = cell?.correctAnswer ?? null;

  return (
    <div
      className={clsx(
        style.cell,
        isFilled && style.filled,
        (onSelect && answer === null) && style.interactive
      )}
      title={answer ?? "Ячейка"}
      onClick={onSelect}
    >
      {isFilled && (
        <div className={style.content}>

          {answer && (
            <>
              <img src="/Note.svg" alt="Note" />
              <div className={style.texts}>
                <span className={style.title}>{answer}</span>
              </div>
            </>
          )}
        </div>
      )}
    </div>
  );
};

export default CellViewTable;