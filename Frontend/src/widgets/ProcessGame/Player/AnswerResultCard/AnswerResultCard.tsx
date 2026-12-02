import styles from "./AnswerResultCard.module.css";

type AnswerResultCardProps = {
  isCorrect: boolean;
  category: string;
  cost: number;
  requested?: string;
  correctAnswer?: string;
  teamName: string;
};

const AnswerResultCard = ({
  isCorrect,
  category,
  cost,
  requested,
  correctAnswer,
  teamName,
}: AnswerResultCardProps) => (
  <div className={`${styles.result} ${isCorrect ? "" : styles.wrong}`}>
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
            ? "Правильный ответ дала команда:"
            : "Неправильный ответ дала команда:"}
        </span>
        <strong>{teamName}</strong>
      </div>
      <div className={styles.score}>
        {isCorrect ? "+" : "−"}{cost}
      </div>
    </section>
  </div>
);

export default AnswerResultCard;