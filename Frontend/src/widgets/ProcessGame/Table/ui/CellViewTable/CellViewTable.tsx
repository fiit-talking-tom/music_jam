import style from "./CellViewTable.module.css"
import clsx from "clsx";
import type { CellView } from "@/widgets/ProcessGame/Table/modal/types.ts";

type CellViewProps = {
  cell : CellView | null
}

const CellViewTable = ({ cell } : CellViewProps) => {
  const isFilled = !!cell?.questionId;
  const answer = cell?.correctAnswer ?? null;

  return (
    <div
      className={clsx(
        style.cell,
        isFilled && style.filled
      )}
      title={answer ?? "Ячейка"}
    >
      {isFilled && (
        <div className={style.content}>
          <img src="/Note.svg" alt="Note" />
          {answer && (
            <div className={style.texts}>
              <span className={style.title}>{answer}</span>
            </div>
          )}
        </div>
      )}
    </div>
  );
};

export default CellViewTable;