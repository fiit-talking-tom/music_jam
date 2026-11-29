import styles from "./AnswerCardHost.module.css"
import { useState } from "react";
import { useEditScore } from "@/features/game-process/api/useEditScore.ts";
import { useParams } from "react-router-dom";
import { useAcceptAnswer } from "@/features/game-process/api/useAcceptAnswer.ts";
import { useWrongAnswer } from "@/features/game-process/api/useWrongAnswer.ts";

type AnswerCardProps = {
  teamId : string;
  teamName : string;
  category : string;
  cost : number;
  requested : string;
  correctAnswer : string;
}

type ScoreCard = {
  offerScore : number;
  highlighted? : boolean;
}

const AnswerCardHost = ({teamId, teamName, category, cost, requested, correctAnswer} : AnswerCardProps) => {
  const { gameId } = useParams<string>();
  const [score, setScore] = useState(0);
  const [customScore, setCustomScore] = useState(0);
  const { editScore } = useEditScore(gameId!);
  const { acceptAnswer } = useAcceptAnswer(gameId!);
  const { wrongAnswer } = useWrongAnswer(gameId!);

  const SCORE_OPTIONS: ScoreCard[] = [
    { offerScore: cost / 2 },
    { offerScore: cost, highlighted: true },
    { offerScore: cost + cost / 2 }
  ];

  const submitCustom = () => {
    const value = customScore;
    if (Number.isNaN(value)) return;
    setScore(value);
    setCustomScore(0);
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') submitCustom();
  };

  const handleSuccessAnswer = async () => {
    editScore(teamId, score);
    await acceptAnswer(
      cost,
      category,
      requested,
      correctAnswer,
      teamId,
    );
  }

  const handleWrongAnswer = async () => {
    editScore(teamId, -cost);
    await wrongAnswer(
      cost,
      category,
      requested,
      correctAnswer,
      teamId,
    );
  }

  const handleReset = () => {
    setScore(0);
  }

  return (
    <section className={styles.answerCard}>
      <div className={styles.content}>
        <header className={styles.header}>
          <div className={styles.category}>{category}</div>
          <div className={styles.cost}>{cost}</div>
        </header>

        <div className={styles.body}>
          <div>
            <div className={styles.toName}>
              <span className={styles.toNameLabel}>Нужно назвать:</span>
              <span className={styles.toNameValue}>{requested}</span>
            </div>

            <div className={styles.answer}>
              <h2 className={styles.answerTitle}>{correctAnswer}</h2>
            </div>
          </div>

          <div className={styles.panel}>
            <div className={styles.teamBlock}>
              <span className={styles.teamLabel}>Отвечает</span>
              <span className={styles.teamName}>{teamName}</span>
            </div>

            <div className={styles.scoring}>
              <div className={styles.chips}>
                {SCORE_OPTIONS.map(({offerScore, highlighted}) => (
                  <button
                    key={offerScore}
                    type="button"
                    className={[styles.chip, highlighted && styles.chipHighlighted]
                      .filter(Boolean)
                      .join(' ')}
                    onClick={() => setScore(offerScore)}
                  >
                    {offerScore}
                  </button>
                ))}
              </div>

              <input
                className={styles.customInput}
                type="number"
                inputMode="numeric"
                placeholder="Введите кастомный балл"
                aria-label="Кастомный балл"
                value={customScore}
                onChange={(e) => setCustomScore(Number(e.target.value))}
                onKeyDown={handleKeyDown}
                onBlur={submitCustom}
              />
            </div>

            <div className={styles.actions}>
              <button
                type="button"
                className={`${styles.button} ${styles.buttonRaised}`}
                onClick={handleSuccessAnswer}
              >
                Правильный ответ
              </button>
              <button
                type="button"
                className={`${styles.button} ${styles.buttonRaised}`}
                onClick={handleWrongAnswer}
              >
                Неправильный ответ
              </button>
              <button type="button" className={styles.button} onClick={handleReset}>
                Сбросить
              </button>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
};

export default AnswerCardHost;