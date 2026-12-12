import styles from "./WaitingRoomViewerPage.module.css";
import { GameInfoCard } from "@/widgets/WaitingRoom/ui/GameInfoCard/GameInfoCard.tsx";
import { TeamList } from "@/widgets/WaitingRoom/ui/TeamList/TeamList.tsx";
import { GameCover } from "@/widgets/WaitingRoom/ui/GameCover/GameCover.tsx";
import { useRoomTeams } from "@/features/join-game/api/useRoomTeams.ts";
import { useJoinRoom } from "@/features/join-game/api/useJoinGame.ts";
import { useParams } from "react-router-dom";
import { useRoundStartedListener } from "@/features/game-process/api/useRoundStartedListener.ts";
import { WaitingRoomStatus } from "@/widgets/WaitingRoom/ui/WaitingRoomStatus/WaitingRoomStatus.tsx";
import { useInviteInfoGame } from "@/entities/game";
import { useSignalR } from "@/features/signalr-connection";
import { useEffect } from "react";
import { useNavigate } from "react-router";

const WaitingRoomViewerPage = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { connection } = useSignalR();
  const navigate = useNavigate();
  const { teams, isReady: teamsReady } = useRoomTeams();
  const { isJoined} = useJoinRoom(gameId!, "viewer", null);
  const { isSuccess: inviteReady, isError: inviteIsError, error: inviteError } =
    useInviteInfoGame(gameId, isJoined);
  useRoundStartedListener(gameId!);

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

  if (teams && teams.length === 0) {
    return (
      <div>
        Команд пока нет
      </div>
    )
  }

  const error = inviteIsError ? inviteError : null;
  const isReady = isJoined && teamsReady && inviteReady;

  if (error || !isReady) {
    return <WaitingRoomStatus error={error} />;
  }

  return (
    <main className={styles.container}>
      <h1>Зал ожидания</h1>

      <div className={styles.content}>
        <GameInfoCard />
        <TeamList teams={teams} />
        <GameCover />
      </div>
    </main>
  );
};

export default WaitingRoomViewerPage;