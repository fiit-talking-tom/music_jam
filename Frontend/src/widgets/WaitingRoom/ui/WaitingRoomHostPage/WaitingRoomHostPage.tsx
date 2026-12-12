import { GameInfoCard } from "@/widgets/WaitingRoom/ui/GameInfoCard/GameInfoCard.tsx";
import { TeamList } from "@/widgets/WaitingRoom/ui/TeamList/TeamList.tsx";
import styles from "./WaitingRoomHostPage.module.css";
import { useRoomTeams } from "@/features/join-game/api/useRoomTeams.ts";
import { useJoinRoom } from "@/features/join-game/api/useJoinGame.ts";
import { useKickTeam } from "@/features/join-game/api/useKickTeam.ts";
import { useParams } from "react-router-dom";
import { useStartRound } from "@/features/game-process/api/useStartRound.ts";
import { useRoundStartedListener } from "@/features/game-process/api/useRoundStartedListener.ts";
import { WaitingRoomStatus } from "@/widgets/WaitingRoom/ui/WaitingRoomStatus/WaitingRoomStatus.tsx";
import { useInviteInfoGame } from "@/entities/game";
import { ConfirmDialog } from "@/shared/ui/ConfirmDialog/ConfirmDialog.tsx";
import { useState } from "react";
import { useCloseGame } from "@/features/game-process/api/useCloseGame.ts";
import { useNavigate } from "react-router";


const WaitingRoomHostPage = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const navigate = useNavigate();
  const { teams, isReady: teamsReady } = useRoomTeams();
  const { isJoined } = useJoinRoom(gameId!, "host", null);
  const { startRound } = useStartRound(gameId!);
  const { isSuccess: inviteReady, isError: inviteIsError, error: inviteError } =
    useInviteInfoGame(gameId, isJoined);
  const { kickTeam } = useKickTeam(gameId!);
  const { closeGame } = useCloseGame(gameId!);
  const [isCloseDialogOpen, setIsCloseDialogOpen] = useState(false);
  const [isClosing, setIsClosing] = useState(false);

  useRoundStartedListener(gameId!);

  const error = inviteIsError ? inviteError : null;
  const isReady = isJoined && teamsReady && inviteReady;

  if (error || !isReady) {
    return (
      <>
        <WaitingRoomStatus error={error} />
      </>
    );
  }

  const handleCloseGame = async () => {
    setIsClosing(true);
    try {
      const res = await closeGame();
      if (res) navigate("/");
    } finally {
      setIsClosing(false);
      setIsCloseDialogOpen(false);
    }
  };

  return (
    <>
      <main className={styles.container}>
        <div className={styles.titleGroup}>
          <button
            type="button"
            className={styles.back}
            onClick={() => navigate("/")}
            aria-label="Назад"
          >
            <img src="/BackButton.svg" alt="Назад"/>
          </button>
          <h1>Зал ожидания</h1>
        </div>

        <div className={styles.content}>
          <GameInfoCard />
          <TeamList teams={teams} onKickTeam={kickTeam} />
        </div>
        <div className={styles.buttons}>
          <div className={styles.start}>
            <button
              type="button"
              className={styles.startGame}
              onClick={async () => {
                await startRound(0);
              }}
            >
              <span className={styles.titleButton}>
                Начать игру
              </span>
            </button>
          </div>
          <div className={styles.finish}>
            <button
              type="button"
              className={styles.closeGame}
              onClick={() => setIsCloseDialogOpen(true)}
            >
            <span className={styles.titleButton}>
              Завершить игру
            </span>
            </button>
          </div>
        </div>
        <ConfirmDialog
          open={isCloseDialogOpen}
          title="Завершить игру?"
          description="Игра закончится для всех участников. Это действие нельзя отменить."
          confirmText="Завершить"
          isLoading={isClosing}
          onConfirm={handleCloseGame}
          onCancel={() => setIsCloseDialogOpen(false)}
        />
      </main>
    </>
  );
};

export default WaitingRoomHostPage;