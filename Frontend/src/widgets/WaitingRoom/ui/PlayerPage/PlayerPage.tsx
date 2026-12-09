import styles from "./PlayerPage.module.css";
import { GameInfoCard } from "@/widgets/WaitingRoom/ui/GameInfoCard/GameInfoCard.tsx";
import { TeamList } from "@/widgets/WaitingRoom/ui/TeamList/TeamList.tsx";
import { useJoinRoom } from "@/features/join-game/api/useJoinGame.ts";
import { useParams } from "react-router-dom";
import { useRoomTeams } from "@/features/join-game/api/useRoomTeams.ts";
import { useNavigate } from "react-router";
import { useLeaveGame } from "@/features/join-game/api/useLeaveGame.ts";
import { useKicked } from "@/features/join-game/api/useKicked.ts";

type Props = {
  teamName : string;
}

const PlayerPage = ({ teamName } : Props) => {
  const navigate = useNavigate();
  const { gameId } = useParams<{ gameId: string }>();
  const { teams } = useRoomTeams();
  const { currentTeam } = useJoinRoom(gameId!, 'player', teamName);
  const { leaveGame, isLeaving } = useLeaveGame(gameId!, currentTeam?.teamId);

  useKicked();

  const handleLeave = async () => {
    const ok = await leaveGame();
    if (ok) navigate("/");
  }

  return (
    <>
      <main className={styles.container}>
        <div className={styles.footer}>
          <div className={styles.titleGroup}>
            <button
              type="button"
              className={styles.back}
              onClick={() => navigate("/")}
              aria-label="Назад"
            >
              <img src="/BackButton.svg" alt="BackPacks"/>
            </button>
            <h1>Зал ожидания</h1>
          </div>
          <button
            type="button"
            className={styles.close}
            onClick={handleLeave}
            disabled={isLeaving}
            aria-label="Выйти из игры"
          >
            <span className={styles.closeText}>Выйти из игры</span>
            <img className={styles.closeIcon} src="/LogOut.svg" alt="" />
          </button>
        </div>

        <div className={styles.content}>
          <GameInfoCard />

          <TeamList
            teams={teams}
            myTeamId={currentTeam?.teamId}
          />
        </div>
      </main>
    </>
  );
};

export default PlayerPage;