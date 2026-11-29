
import Modal from "@/shared/ui/Modal/Modal";
import styles from "./AnswerResultModal.module.css";

type AnswerResultModalProps = {
  isOpen: boolean;
  isCorrect: boolean;
  category: string;
  cost: number;
  requested: string;
  correctAnswer: string
  answer: string;
  teamName: string;
  onClose: () => void;
};

const AnswerResultModal = ({
  isOpen,
  isCorrect,
  category,
  cost,
  requested,
  correctAnswer,
  teamName,
  onClose,
}: AnswerResultModalProps) => {
  return (
    <Modal
      isOpen={isOpen}
      title=""
      onClose={onClose}
      canClose={false}
    >
      <div
        className={`${styles.result} ${
          isCorrect ? styles.correct : styles.wrong
        }`}
      >
        <header className={styles.header}>
          <div className={styles.category}>{category}</div>
          <div className={styles.cost}>{cost}</div>
        </header>

        <section className={styles.question}>
          <div className={styles.requested}>
            <span>Нужно назвать:</span>
            <span>{requested}</span>
          </div>

          <div className={styles.answer}>
            <div className={styles.correctAnswer}>
              {correctAnswer}
            </div>
          </div>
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
            {isCorrect ? "+" : "-"}{cost}
          </div>
        </section>
      </div>
    </Modal>
  );
};

export default AnswerResultModal;
