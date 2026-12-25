import styles from "./AnswerResultCard.module.css";

type AnswerResultCardProps = {
  isCorrect: boolean;
  category: string;
  cost: number;
  requested?: string;
  correctAnswer?: string;
  teamName: string | null;
  score?: number;
};

const AnswerResultCard = ({
  isCorrect,
  category,
  cost,
  requested,
  correctAnswer,
  teamName,
  score,
}: AnswerResultCardProps) => {
  const noAnswer = teamName === null;
  const stateClass = noAnswer ? styles.noAnswer : isCorrect ? "" : styles.wrong;

  return (
    <div className={`${styles.result} ${stateClass}`}>
      <header className={styles.header}>
        <div className={styles.category}>{category}</div>
        <div className={styles.cost}>{cost}</div>
      </header>

      <section className={styles.question}>
        {requested && (
          <div className={styles.requested}>
            <span>Нужно назвать:</span>
            <span>{requested}</span>
          </div>
        )}
        {correctAnswer && (
          <div className={styles.correctAnswer}>{correctAnswer}</div>
        )}
      </section>

      <section className={styles.outcome}>
        <div className={styles.outcomeText}>
        <span>
          {isCorrect
            ?
            teamName === null
              ? "Никто не дал правильный ответ"
              : "Правильный ответ дала команда:"
            : "Неправильный ответ дала команда:"}
        </span>
          {teamName !== null && <strong>{teamName}</strong>}
        </div>
        {!noAnswer && score !== undefined && (
          <div className={styles.score}>
            {isCorrect ? "+" : score !== 0 ? "-" : ""}
            {Math.abs(score)}
          </div>
        )}
      </section>
    </div>
  );
}

export default AnswerResultCard;