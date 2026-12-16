import styles from "./WaitingRoomPlayerPage.module.css";
import { GameInfoCard } from "@/widgets/WaitingRoom/ui/GameInfoCard/GameInfoCard.tsx";
import { TeamList } from "@/widgets/WaitingRoom/ui/TeamList/TeamList.tsx";
import { useJoinRoom } from "@/features/join-game/api/useJoinGame.ts";
import { useParams } from "react-router-dom";
import { useRoomTeams } from "@/features/join-game/api/useRoomTeams.ts";
import { useNavigate } from "react-router";
import { useLeaveGame } from "@/features/join-game/api/useLeaveGame.ts";
import { useRoundStartedListener } from "@/features/game-process/api/useRoundStartedListener.ts";
import { useKicked } from "@/features/join-game/api/useKicked.ts";
import { useInviteInfoGame } from "@/entities/game";
import { WaitingRoomStatus } from "@/widgets/WaitingRoom/ui/WaitingRoomStatus/WaitingRoomStatus.tsx";
import { useSignalR } from "@/features/signalr-connection";
import { useEffect } from "react";

type Props = {
  teamName : string;
}

const WaitingRoomPlayerPage = ({ teamName } : Props) => {
  const navigate = useNavigate();
  const { gameId } = useParams<{ gameId: string }>();
  const { connection } = useSignalR();
  const { teams, isReady : teamsReady } = useRoomTeams();
  const { currentTeam, isJoined } = useJoinRoom(gameId!, 'player', teamName);
  const { isSuccess: inviteReady, isError: inviteIsError, error: inviteError } =
    useInviteInfoGame(gameId, isJoined);
  const { leaveTeam, isLeaving } = useLeaveGame(gameId!, currentTeam?.teamId, isJoined);
  useRoundStartedListener(gameId!);

  useKicked();

  useEffect(() => {
    if (!connection) return;

    const handleCloseGame = async () => {
      navigate("/");
    }

    connection.on("CloseGame", handleCloseGame);

    return () => {
      connection.off("CloseGame", handleCloseGame);
    };
  }, [connection]);

  const handleLeave = async () => {
    const ok = await leaveTeam();
    if (ok) navigate("/");
  }

  const error = inviteIsError ? inviteError : null;
  const isReady = isJoined && teamsReady && inviteReady;

  if (error || !isReady) {
    return (
      <>
        <WaitingRoomStatus error={error} />
      </>
    );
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

export default WaitingRoomPlayerPage;
