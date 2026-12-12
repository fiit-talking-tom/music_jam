import { GameInfoCard } from "@/widgets/WaitingRoom/ui/GameInfoCard/GameInfoCard.tsx";
import { TeamList } from "@/widgets/WaitingRoom/ui/TeamList/TeamList.tsx";
import styles from "./HostPage.module.css";
import { useRoomTeams } from "@/features/join-game/api/useRoomTeams.ts";
import { useJoinRoom } from "@/features/join-game/api/useJoinGame.ts";
import { useKickTeam } from "@/features/join-game/api/useKickTeam.ts";
import { useParams } from "react-router-dom";
import { useNavigate } from "react-router";


const HostPage = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const navigate = useNavigate();
  const { teams } = useRoomTeams();
  const { kickTeam } = useKickTeam(gameId!);

  useJoinRoom(gameId!, 'host', null);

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
            <img src="/BackButton.svg" alt="BackPacks"/>
          </button>
          <h1>Зал ожидания</h1>
        </div>

        <div className={styles.content}>
          <GameInfoCard />
          <div className={styles.teamsAndStart}>
            <TeamList teams={teams} onKickTeam={kickTeam} />
            <button>
              Начать игру
            </button>
          </div>
        </div>
      </main>
    </>
  );
};

export default HostPage;