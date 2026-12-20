import { useQuestion } from "@/entities/question";
import styles from "./QuestionSection.module.css";
import { SongPlayer } from "@/features/song/ui/SongPlayer.tsx";
import { getAnswerSongUrl, getQuestionSongUrl } from "@/entities/song/model/getSongUrl.ts";
import { useAskQuestion } from "@/features/game-process/api/useAskQuestion.ts";
import { useParams } from "react-router-dom";
import { useCloseQuestion } from "@/features/game-process/api/useCloseQuestion.ts";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { useState } from "react";
import { useReleaseQuestion } from "@/features/game-process/api/useReleaseQuestion.ts";

export type Phase = "idle" | "question" | "paused" | "answer" | "closed";

export type QuestionSectionProps = {
  questionId: string;
  category: string;
  cost: number;
  phase: Phase;
  onStart: () => void;
  onSkip: () => void;
  onClose: () => void;
};

const QuestionSection = ({ questionId, category, cost, phase, onStart, onSkip, onClose }: QuestionSectionProps) => {
  const { gameId } = useParams();
  const { selectedRoundIdx } = usePackViewContext();
  const { data : question, isLoading, isError } = useQuestion(questionId);
  const { askQuestion } = useAskQuestion(gameId!);
  const { releaseQuestion } = useReleaseQuestion(gameId!);
  const { closeQuestion } = useCloseQuestion(gameId!)

  const [questionReady, setQuestionReady] = useState(false);
  const [answerReady, setAnswerReady] = useState(false);

  const canStart = questionReady && answerReady;

  const handleAction = async () => {
    switch (phase) {
      case "idle":
        if (!canStart) return;
        await askQuestion(selectedRoundIdx, cost, category);
        onStart();
        break;

      case "question":
      case "paused":
        await releaseQuestion(selectedRoundIdx, cost, category);
        onSkip();
        break;

      case "answer":
        await closeQuestion(selectedRoundIdx, cost, category);
        onClose();
        break;
    }
  };

  if (isLoading) return <div className={styles.root}>Загрузка…</div>;
  if (isError || !question) return <div className={styles.root}>Не удалось загрузить вопрос</div>;

  return (
    <section className={styles.root}>
      <header className={styles.header}>
        <h2 className={styles.category}>{category}</h2>
        <span className={styles.cost}>{cost}</span>
      </header>

      <div className={styles.field}>
        <span className={styles.label}>Что нужно назвать</span>
        <div className={styles.box}>{question.requested}</div>
      </div>

      <div className={styles.field}>
        <span className={styles.label}>Правильный ответ</span>
        <div className={`${styles.box} ${styles.correct}`}>
          <strong className={styles.answer}>{question.correctAnswer}</strong>
        </div>
      </div>

      <div className={styles.tracks}>
        <SongPlayer
          title="Трек вопроса"
          songUrl={getQuestionSongUrl(questionId)}
          playing={phase === "question"}
          onReadyChange={setQuestionReady}
        />
        <SongPlayer
          title="Трек ответа"
          songUrl={getAnswerSongUrl(questionId)}
          playing={phase === "answer"}
          onReadyChange={setAnswerReady}
        />
      </div>
      <div className={styles.buttons}>
        {phase === "closed"
          ?
            (
              <div className={styles.playedQuestion}>
                <span>Этот вопрос уже был сыгран</span>
              </div>
            )
          :
            (
              <button
                className={`${styles.launch} ${
                  phase === "question" || phase === "paused"
                    ? styles.showAnswer
                    : phase === "answer"
                      ? styles.finish
                      : ""
                }`}
                onClick={handleAction}
                disabled={phase === "idle" && !canStart}
              >
                {phase === "idle" && (canStart ? "Запустить вопрос" : "Загрузка треков…")}
                {(phase === "question" || phase === "paused") && "Показать ответ"}
                {phase === "answer" && "Завершить вопрос"}
              </button>
            )
        }
      </div>

    </section>
  );
};

export default QuestionSection;