import styles from "./Teams.module.css"
import { useRating } from "@/entities/team/api/team.queries.ts";
import { useParams } from "react-router-dom";
import { ResultTeamCard } from "@/widgets/ProcessGame/ResultTeamCard/ResultTeamCard.tsx";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import { useEditScore } from "@/features/game-process/api/useEditScore.ts";
import { useKickTeam } from "@/features/join-game/api/useKickTeam.ts";
import { useRatingSubscription } from "@/features/game-process/api/useRatingSubscription.tsx";

const Teams = () => {
  const { gameId } = useParams();
  const { data : role } = useCheckRole(gameId!);
  const { data : rating } = useRating(gameId!);
  const { editScore } = useEditScore(gameId!);
  const { kickTeam } = useKickTeam(gameId!);

  useRatingSubscription(gameId!);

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

  return (
    <div className={styles.teams}>
      {rating.map((item, index) => {
        return (
          <ResultTeamCard
            teamName={item.teamName}
            winner={index === 0}
            score={item.score}
            isCurrentUser={role?.teamId === item.teamId}
            editScore={role!.role === 'host'
              ? (value) => editScore(item.teamId, value)
              : undefined}
            kickTeam={role!.role === 'host'
              ? () => kickTeam(item.teamId)
              : undefined}
          />
        )
      })}
    </div>
  );
};

export default Teams;