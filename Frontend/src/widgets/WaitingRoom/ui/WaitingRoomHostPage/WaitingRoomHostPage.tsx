import { GameInfoCard } from "@/widgets/WaitingRoom/ui/GameInfoCard/GameInfoCard.tsx";
import { TeamList } from "@/widgets/WaitingRoom/ui/TeamList/TeamList.tsx";
import { GameCover } from "@/widgets/WaitingRoom/ui/GameCover/GameCover.tsx";
import styles from "./WaitingRoomHostPage.module.css";
import { Button } from "@/shared/ui/Button/Button.tsx";
import { useRoomTeams } from "@/features/join-game/api/useRoomTeams.ts";
import { useJoinRoom } from "@/features/join-game/api/useJoinGame.ts";
import { useKickTeam } from "@/features/join-game/api/useKickTeam.ts";
import { useParams } from "react-router-dom";
import Header from "@/widgets/Header/ui/Header.tsx";
// import { useNavigate } from "react-router";
import { useStartRound } from "@/features/game-process/api/useStartRound.ts";
import { useRoundStartedListener } from "@/features/game-process/api/useRoundStartedListener.ts";


const WaitingRoomHostPage = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { teams } = useRoomTeams();
  const { startRound } = useStartRound(gameId!);
  useRoundStartedListener(gameId!);
  // const navigate = useNavigate();
  const { kickTeam } = useKickTeam(gameId!);

  useJoinRoom(gameId!, 'host', null);

  return (
    <>
      <Header />
      <main className={styles.container}>
        <h1>Зал ожидания</h1>

        <div className={styles.content}>
          <GameInfoCard />

          <TeamList teams={teams} onKickTeam={kickTeam} />

          <GameCover />
        </div>

        <Button
          text={"Начать игру"}
          onClick={async () => {
            await startRound(0);

          }}
        />
      </main>
    </>
  );
};

export default WaitingRoomHostPage;