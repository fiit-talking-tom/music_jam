import styles from "./ViewerTeams.module.css";
import { TeamScoreCard } from "@/widgets/ProcessGame/Viewer/TeamScoreCard/TeamScoreCard.tsx";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";

const TOP_COUNT = 5;

const ViewerTeams = () => {
  const { rating } = usePackViewContext();

  if (!rating || rating.length === 0) {
    return (
      <div className={styles.empty}>
        <span className={styles.emptyTitle}>Пока нет ни одной команды</span>
        <span className={styles.emptyText}>
          Результаты появятся, когда команды присоединятся к игре
        </span>
      </div>
    );
  }

  const topTeams = [...rating]
    .slice(0, TOP_COUNT);

  return (
    <div className={styles.teams}>
      {topTeams.map((item, index) => (
        <TeamScoreCard
          key={item.teamId}
          teamName={item.teamName}
          score={item.score}
          winner={index === 0}
        />
      ))}
    </div>
  );
};

export default ViewerTeams;