import { SignalRProvider } from "@/features/signalr-connection";
import { useParams } from "react-router-dom";
import { useCheckHost } from "@/features/auth/api/useCheckHost.ts";
import style from "@/pages/WaitingRoomPage/WaitingRoomPage.module.css";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import HostGamePage from "@/widgets/ProcessGame/Host/HostGamePage/HostGamePage.tsx";
import ViewerGamePage from "@/widgets/ProcessGame/Viewer/ViewerGamePage/ViewerGamePage.tsx";
import PlayerGamePage from "@/widgets/ProcessGame/Player/PlayerGamePage/PlayerGamePage.tsx";

const PlayingGamePage = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { data : isHost, isLoading, isError } = useCheckHost(gameId!);
  const { data : checkRoleResponse } = useCheckRole(gameId!)

  if (!gameId || isLoading) return null;
  if (isError) {
    return (
      <div className={style.error}>
        <h1>Игра по такому адресу не найдена :(</h1>
      </div>
    )
  }

  return (
    <SignalRProvider>
      {isHost && <HostGamePage />}
      {checkRoleResponse!.role === 'player' && <PlayerGamePage/>}
      {checkRoleResponse!.role === 'viewer' && <ViewerGamePage/>}
    </SignalRProvider>
  );
};

export default PlayingGamePage;