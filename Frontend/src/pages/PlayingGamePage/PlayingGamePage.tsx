import { SignalRProvider } from "@/features/signalr-connection";
import { useParams } from "react-router-dom";
import style from "@/pages/WaitingRoomPage/WaitingRoomPage.module.css";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import HostGamePage from "@/widgets/ProcessGame/Host/HostGamePage/HostGamePage.tsx";
import ViewerGamePage from "@/widgets/ProcessGame/Viewer/ViewerGamePage/ViewerGamePage.tsx";
import PlayerGamePage from "@/widgets/ProcessGame/Player/PlayerGamePage/PlayerGamePage.tsx";
import { PackViewProvider } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { type PackDto } from "@/entities/pack";
import { usePackByGameId, useRoundsByGameId } from "@/entities/game";
import { usePackView } from "@/widgets/ProcessGame/Table/modal/usePackView.ts";
import type { PackRole, RoundInfo } from "@/widgets/ProcessGame/Table/modal/types.ts";

const PlayingGamePage = () => {
  const { gameId } = useParams<{ gameId: string }>();

  const { data: roleResponse, isLoading: roleLoading, isError: roleError } = useCheckRole(gameId!);
  const { data: pack, isLoading: packLoading, isError: packError } = usePackByGameId(gameId);
  const { data: rounds, isLoading: roundsLoading, isError: roundsError } = useRoundsByGameId(gameId);

  if (!gameId) return <GameNotFound />;
  if (roleLoading || packLoading || roundsLoading) return null; // или <Loader />
  if (roleError || packError || roundsError || !roleResponse || !pack || !rounds) {
    return <GameNotFound />;
  }

  return (
    <SignalRProvider>
      <PlayingGameContent
        gameId={gameId}
        pack={pack}
        rounds={rounds}
        role={roleResponse.role}
      />
    </SignalRProvider>
  );
};

const GameNotFound = () => (
  <div className={style.error}>
    <h1>Игра по такому адресу не найдена :(</h1>
  </div>
);

type ContentProps = {
  gameId: string;
  pack: PackDto;
  rounds: RoundInfo[];
  role: PackRole;
};

const PlayingGameContent = ({ gameId, pack, rounds, role }: ContentProps) => {
  const view = usePackView(gameId, pack, role, rounds);

  return (
    <PackViewProvider view={view}>
      {role === "host" && <HostGamePage />}
      {role === "player" && <PlayerGamePage />}
      {role === "viewer" && <ViewerGamePage />}
    </PackViewProvider>
  );
};

export default PlayingGamePage;