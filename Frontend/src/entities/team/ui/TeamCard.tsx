import type { Team } from "../model/types.ts";
import styles from "./TeamCard.module.css";

interface Props {
  team: Team;
  isCurrentUser?: boolean;
  onKick?: (teamId: string) => void;
}

export const TeamCard = ({ team, isCurrentUser, onKick }: Props) => {
  return (
    <div className={`${styles.item} ${isCurrentUser ? styles.itemCurrent : ""}`}>
      {onKick && (
        <button
          type="button"
          className={styles.kickButton}
          onClick={() => onKick(team.teamId)}
          title="Удалить команду"
        >
          ×
        </button>
      )}

      <div className={styles.teamIcon}>
        <img src="/UserIcon.svg" alt="Команда" />
      </div>

      <span className={styles.name}>
        {team.teamName}
      </span>

      {isCurrentUser && (
        <span className={styles.currentUser}>
          Вы
        </span>
      )}

    </div>
  );
};