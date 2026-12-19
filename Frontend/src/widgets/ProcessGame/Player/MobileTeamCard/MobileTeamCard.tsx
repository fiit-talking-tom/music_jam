import styles from "./MobileTeamCard.module.css";

type MobileTeamCardProps = {
  teamName: string;
  score: number;
  scoreWord: string;
  place: number | string;
};

export const MobileTeamCard = ({ teamName, score, scoreWord, place }: MobileTeamCardProps) => {
  return (
    <div className={styles.card}>
      <div className={styles.avatar}>
        <img src="/Team.svg" alt="Команда" />
      </div>

      <div className={styles.title}>
        <span className={styles.name}>
          {teamName}{" "}
        </span>
      </div>

      <span className={styles.score}>
        <span className={styles.scoreValue}>{score} {scoreWord}</span>
        <span className={styles.place}>({place} место)</span>
      </span>
    </div>
  );
};