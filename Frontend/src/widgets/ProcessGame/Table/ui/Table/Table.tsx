import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import styles from "./Table.module.css"
import CellViewTable from "@/widgets/ProcessGame/Table/ui/CellViewTable/CellViewTable.tsx";
import clsx from "clsx";
import type { SelectedCell } from "@/widgets/ProcessGame/Process/ui/Process.tsx";

type TableProps = {
  onCellSelect?: (cell: SelectedCell) => void;
};

const Table = ({ onCellSelect } : TableProps) => {
  const { game, round, rounds, selectedRoundIdx, selectRound, isRoundLocked } = usePackViewContext();
  console.log("Какие раунды сыграли", game.playedRounds);
  return (
    <div>
      <div className={styles.roundSwitcher} role="tablist">
        {rounds.map((r, i) => (
          <button
            key={i}
            className={clsx(styles.roundTab, i === selectedRoundIdx && styles.active)}
            type="button"
            role="tab"
            aria-selected={i === selectedRoundIdx}
            disabled={isRoundLocked(i)}
            onClick={() => selectRound(i)}
          >
            {r.name}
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
                        ? () => onCellSelect({ questionId: cell.questionId!, category, cost })
                        : undefined
                    }
                  />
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