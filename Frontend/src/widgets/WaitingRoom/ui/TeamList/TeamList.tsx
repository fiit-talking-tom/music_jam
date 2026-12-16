import styles from "./TeamList.module.css";
import { type Team, TeamCard } from "@/entities/team";

interface Props {
  teams: Team[];
  myTeamId? : string;
  onKickTeam?: (teamId: string) => void;
}

export const TeamList = ({ teams, myTeamId, onKickTeam }: Props) => {
  if (teams.length === 0) {
    return (
      <div className={styles.emptyListTeams}>
        <div className={styles.emptyTitle}>Здесь пока никого нет</div>
        <p className={styles.emptyText}>Скажите код командам или поделитесь ссылкой</p>
      </div>
    )
  }
  return (
    <section className={styles.container}>
      <div className={styles.scroll}>
        <div className={styles.list}>
          {teams.map((team) => (
            <TeamCard
              key={team.teamId}
              team={team}
              isCurrentUser={team.teamId === myTeamId}
              onKick={onKickTeam}
            />
          ))}
        </div>
      </div>
    </section>
  );
};