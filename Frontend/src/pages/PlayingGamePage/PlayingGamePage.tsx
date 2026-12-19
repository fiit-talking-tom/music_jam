import { SignalRProvider, useSignalR } from "@/features/signalr-connection";
import { useParams } from "react-router-dom";
import style from "@/pages/WaitingRoomPage/WaitingRoomPage.module.css";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import HostGamePage from "@/widgets/ProcessGame/Host/HostGamePage/HostGamePage.tsx";
import ViewerGamePage from "@/widgets/ProcessGame/Viewer/ViewerGamePage/ViewerGamePage.tsx";
import PlayerGamePage from "@/widgets/ProcessGame/Player/PlayerGamePage/PlayerGamePage.tsx";
import { PackViewProvider } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { type GameState, useGameState, useRoundsByGameId } from "@/entities/game";
import { usePackView } from "@/widgets/ProcessGame/Table/modal/usePackView.ts";
import type { PackRole } from "@/widgets/ProcessGame/Table/modal/types.ts";
import { useConnectGame } from "@/features/game-process/api/useConnectGame.ts";
import { useEffect } from "react";
import { useRating } from "@/entities/team/api/team.queries.ts";
import type { TeamRating } from "@/entities/team";
import { useRatingSubscription } from "@/features/game-process/api/useRatingSubscription.tsx";

const PlayingGamePage = () => {
  const { gameId } = useParams<{ gameId: string }>();

  const { data: roleResponse, isLoading: roleLoading, isError: roleError } = useCheckRole(gameId!);
  const { data : gameState, isLoading, isError } = useGameState(gameId);
  const { data: rounds, isLoading: roundsLoading, isError: roundsError } = useRoundsByGameId(gameId);
  const { data : rating } = useRating(gameId!);

  if (!gameId) return <GameNotFound />;
  if (roleLoading || isLoading || roundsLoading || !gameState) return null; // или <Loader />
  if (roleError || isError || roundsError || !roleResponse || !rounds) {
    return <GameNotFound />;
  }

  return (
    <SignalRProvider>
      <PlayingGameContent
        gameId={gameId}
        gameState={gameState}
        rounds={rounds}
        rating={rating}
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
  gameState: GameState;
  rounds : string[]
  rating? : TeamRating[]
  role: PackRole;
};

const PlayingGameContent = ({ gameId, gameState, rounds, rating, role }: ContentProps) => {
  const view = usePackView(gameId, gameState, rounds, rating, role);
  const connect = useConnectGame();
  const { state } = useSignalR();

  useRatingSubscription(gameId, ({ teamId, score }) => {
    view.updateTeamScore(teamId, score);
  });

  useEffect(() => {
    if (state === "connected") {
      connect();
    }
  }, [state, connect]);

  return (
    <PackViewProvider view={view}>
      {role === "host" && <HostGamePage />}
      {role === "player" && <PlayerGamePage />}
      {role === "viewer" && <ViewerGamePage />}
    </PackViewProvider>
  );
};

export default PlayingGamePage;