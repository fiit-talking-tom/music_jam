import styles from "./ResultTeamCard.module.css";
import { EditableScore } from "@/widgets/ProcessGame/EditableScore/EditableScore.tsx";

interface Props {
  teamName: string;
  score: number | string;
  winner?: boolean;
  isCurrentUser?: boolean;
  editScore?: (value: number) => void | Promise<unknown>;
  kickTeam?: () => void;
}

export const ResultTeamCard = ({
  teamName,
  score,
  winner,
  isCurrentUser,
  editScore,
  kickTeam,
}: Props) => {
  const className = [
    styles.card,
    winner ? styles.winner : "",
    isCurrentUser ? styles.current : "",
  ]
    .filter(Boolean)
    .join(" ");

  return (
    <div className={className}>
      {kickTeam && (
        <button
          type="button"
          className={styles.iconButton}
          onClick={kickTeam}
          title="Удалить команду"
        >
          <img className={styles.icon} src="/Cross.svg" alt={teamName} />
        </button>
      )}

      <div className={styles.avatar}>
        <img src="/Team.svg" alt="Команда" />
      </div>

      <span className={styles.name}>{teamName}</span>

      {isCurrentUser && <span className={styles.badge}>Вы</span>}

      <EditableScore
        score={score}
        onChange={editScore}
      />
    </div>
  );
};