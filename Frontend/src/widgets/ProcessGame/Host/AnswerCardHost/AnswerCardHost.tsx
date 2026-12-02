import styles from "./AnswerCardHost.module.css"
import { useState } from "react";
import { useEditScore } from "@/features/game-process/api/useEditScore.ts";
import { useParams } from "react-router-dom";
import { useAcceptAnswer } from "@/features/game-process/api/useAcceptAnswer.ts";
import { useWrongAnswer } from "@/features/game-process/api/useWrongAnswer.ts";

type AnswerCardProps = {
  roundIdx : number;
  teamId : string;
  teamName : string;
  category : string;
  cost : number;
  requested : string;
  correctAnswer : string;
  onAccepted: () => void;
  onRejected: () => void;
}

type ScoreCard = {
  offerScore : number;
  highlighted? : boolean;
}

const AnswerCardHost = ({
  roundIdx,
  teamId, teamName, category, cost, requested, correctAnswer,
  onAccepted, onRejected,
}: AnswerCardProps) => {
  const { gameId } = useParams<string>();
  const [score, setScore] = useState(0);
  const [customScore, setCustomScore] = useState<number | null>(null);
  const { editScore } = useEditScore(gameId!);
  const { acceptAnswer, isLoading: isAccepting } = useAcceptAnswer(gameId!);
  const { wrongAnswer, isLoading: isRejecting } = useWrongAnswer(gameId!);

  const SCORE_OPTIONS: ScoreCard[] = [
    { offerScore: cost / 2 },
    { offerScore: cost, highlighted: true },
    { offerScore: cost + cost / 2 }
  ];

  const submitCustom = () => {
    const value = customScore;
    if (value === null || Number.isNaN(value)) return;
    setScore(value);
    setCustomScore(null);
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') submitCustom();
  };

  const handleSuccessAnswer = async () => {
    const result = await acceptAnswer(teamId, roundIdx, cost, category, score);
    if (!result) return;

    await editScore(teamId, score);

    onAccepted();
  };

  const handleWrongAnswer = async () => {
    const result = await wrongAnswer(teamId, roundIdx, cost, category, score);
    if (!result) return;
    await editScore(teamId, -cost);
    onRejected();
  };

  const handleReset = () => {
    setScore(0);
  }

  return (
    <section className={styles.card}>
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
              <div className={styles.custom}>
                <input
                  className={styles.customInput}
                  type="number"
                  inputMode="numeric"
                  placeholder="Введите кастомный балл"
                  aria-label="Кастомный балл"
                  value={customScore ?? ""}
                  onChange={(e) => {
                    const value = e.target.value;
                    setCustomScore(value === "" ? null : Number(value));
                  }}
                  onKeyDown={handleKeyDown}
                  onBlur={submitCustom}
                />
              </div>
            </div>

            <div className={styles.actions}>
              <button
                type="button"
                className={`${styles.button} ${styles.buttonRaised}`}
                onClick={handleSuccessAnswer}
                disabled={isAccepting || isRejecting}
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