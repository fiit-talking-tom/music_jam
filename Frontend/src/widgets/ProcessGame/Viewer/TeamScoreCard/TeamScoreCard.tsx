import styles from "./TeamScoreCard.module.css";

type Props = {
  teamName: string;
  score: number | string;
  winner?: boolean;
}

export const TeamScoreCard = ({ teamName, score, winner }: Props) => {
  return (
    <div className={winner ? `${styles.card} ${styles.winner}` : styles.card}>
      <div className={styles.avatar}>
        <img src="/Team.svg" alt="Команда" />
      </div>

      <div className={styles.title}>
        <span className={styles.name}>{teamName}</span>
      </div>

      <span className={styles.score}>{score}</span>
    </div>
  );
};