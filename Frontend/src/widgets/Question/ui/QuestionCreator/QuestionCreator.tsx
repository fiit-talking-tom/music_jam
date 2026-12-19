import styles from "./QuestionCreator.module.css"
import { QuestionForm } from "@/features/question";
import PackQuestionsSection from "@/widgets/Pack/ui/PackQuestionsSection/PackQuestionsSection.tsx";
import TrackPanel from "@/widgets/Question/ui/TrackPanel/TrackPanel.tsx";
import type { Track } from "@/features/song/model/types.ts";

type QuestionCreatorProps = {
  items: Track[]
  add: (files: File[]) => void
  remove: (id: string) => void
}

const QuestionCreator = ({ items, add, remove } : QuestionCreatorProps) => {
  return (
    <div className={styles.createForm}>
      <section className={styles.column}>
        <div className={styles.name}>Создание вопроса</div>
        <QuestionForm tracks={items} onRemove={remove}/>
      </section>
      <section className={`${styles.column} ${styles.dropColumn}`}>
        <TrackPanel tracks={items} onAdd={add} onRemove={remove} />
      </section>
      <section className={styles.column}>
        <PackQuestionsSection scrollSide={'right'} />
      </section>
    </div>
  );
};

export default QuestionCreator;