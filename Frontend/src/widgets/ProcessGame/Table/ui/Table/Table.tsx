import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import styles from "./Table.module.css"
import CellViewTable from "@/widgets/ProcessGame/Table/ui/CellViewTable/CellViewTable.tsx";
import clsx from "clsx";
import type { SelectedCell } from "@/widgets/ProcessGame/Host/Process/ui/Process.tsx";
import { usePlayerGame } from "@/features/game-process/api/usePlayerGame.ts";
import ActiveCellView from "@/widgets/ProcessGame/Table/ui/ActiveCellView/ActiveCellView.tsx";

type TableProps = {
  onCellSelect?: (cell: SelectedCell, status : boolean) => void;
};

const Table = ({ onCellSelect } : TableProps) => {
  const { round, allRounds, selectedRoundIdx, selectRound, isRoundLocked } = usePackViewContext();
  const { question } = usePlayerGame();
  return (
    <div className={styles.table}>
      <div className={styles.roundSwitcher} role="tablist">
        {allRounds.map((r, i) => (
          <button
            key={i}
            className={clsx(styles.roundTab, i === selectedRoundIdx && styles.active)}
            type="button"
            role="tab"
            aria-selected={i === selectedRoundIdx}
            disabled={isRoundLocked(i)}
            onClick={() => selectRound(i)}
          >
            {r}
          </button>
        ))}
      </div>

      <table className={styles.gameTable}>
        <thead>
          <tr>
            <th className={styles.cornerCell}>
              Категория / Цена
            </th>
            {round.costs.map((cost, cIdx) => (
              <th key={cIdx} className={styles.costTh}>
                <div className={styles.thContent}>
                  <span className={styles.costName}>
                    {cost}
                  </span>
                </div>
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
        {round.categories.map((category, row) => (
          <tr key={row}>
            <td className={styles.catTd}>
              <div className={styles.tdContent}>
                <span className={styles.catName}>
                  {category}
                </span>
              </div>
            </td>

            {round.costs.map((cost, col) => {
              const cell = round.questions[row][col];
              return (
                <td key={col} className={styles.cellTd}>
                  {!(question !== null && cost === question.cost && question.category === category)
                    ?
                      <CellViewTable
                        cell={{
                          cost,
                          category,
                          questionId: cell.questionId ?? null,
                          correctAnswer: cell.correctAnswer ?? null,
                          status: cell.state,
                        }}
                        onSelect={
                          onCellSelect && cell.questionId
                            ? () => onCellSelect({ questionId: cell.questionId!, category, cost }, cell.state === 'played')
                            : undefined
                        }
                      />
                    :
                      <ActiveCellView />
                  }
                </td>
              );
            })}
          </tr>
        ))}
        </tbody>
      </table>
    </div>
  );
};

export default Table;