import { useQuestion } from "@/entities/question";
import styles from "./QuestionSection.module.css";
import { SongPlayer } from "@/features/song/ui/SongPlayer.tsx";
import { getAnswerSongUrl, getQuestionSongUrl } from "@/entities/song/model/getSongUrl.ts";
import { useAskQuestion } from "@/features/game-process/api/useAskQuestion.ts";
import { useParams } from "react-router-dom";
import { useCloseQuestion } from "@/features/game-process/api/useCloseQuestion.ts";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";

export type Phase = "idle" | "question" | "paused" | "answer";

export type QuestionSectionProps = {
  questionId: string;
  category: string;
  cost: number;
  phase: Phase;
  onStart: () => void;
  onSkip: () => void;
};

const QuestionSection = ({ questionId, category, cost, phase, onStart, onSkip }: QuestionSectionProps) => {
  const { gameId } = useParams();
  const { roundIndex } = usePackViewContext();
  const { data : question, isLoading, isError } = useQuestion(questionId);
  const { askQuestion } = useAskQuestion(gameId!);
  const { closeQuestion } = useCloseQuestion(gameId!)

  const handleStart = async () => {
    await askQuestion(roundIndex, cost, category)
    onStart();
  }

  const handleEnd = async () => {
    await closeQuestion(roundIndex, cost, category)
    onSkip();
  }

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
        <SongPlayer title="Трек вопроса" songUrl={getQuestionSongUrl(questionId)} playing={phase === "question"}/>
        <SongPlayer title="Трек ответа" songUrl={getAnswerSongUrl(questionId)} playing={phase === "answer"} />
      </div>

      <button
        className={styles.launch}
        onClick={handleStart}
      >
        Запустить
      </button>
      <button
        className={styles.launch}
        onClick={handleEnd}
      >
        Пропустить вопрос
      </button>
    </section>
  );
};

export default QuestionSection;