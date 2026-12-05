import { SignalRProvider } from "@/features/signalr-connection";
import { useParams } from "react-router-dom";
import { SelectRolePage } from "@/widgets/WaitingRoom/ui/SelectRolePage/SelectRolePage";
import { useCheckHost } from "@/features/auth/api/useCheckHost.ts";
import style from "./WaitingRoomPage.module.css";
import WaitingRoomHostPage from "@/widgets/WaitingRoom/ui/WaitingRoomHostPage/WaitingRoomHostPage.tsx";

const WaitingRoomPage = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { data : isHost, isLoading, isError } = useCheckHost(gameId!);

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
      {isHost && <WaitingRoomHostPage />}
      {!isHost && <SelectRolePage/>}
    </SignalRProvider>
  );
};

export default WaitingRoomPage;