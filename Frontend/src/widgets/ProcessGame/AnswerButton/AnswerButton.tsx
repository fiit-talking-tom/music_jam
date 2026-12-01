import { useAnswer } from "@/features/game-process/api/useAnswer.ts";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";

type Props = {
  cost : number;
  category : string;
  myTeamId : string;
}

const AnswerButton = ({ cost, category, myTeamId }: Props) => {
  const {  gameId, answeringTeam, blocked, onAnswer } = usePackViewContext();
  const { answer, isLoading } = useAnswer(gameId);

  const canAnswer = answeringTeam === null && !blocked.includes(myTeamId);

  const handleClick = async () => {
    const res = await answer(myTeamId, cost, category, "");
    if (res) onAnswer(res); // отправителю событие не приходит
  };

  return <button disabled={!canAnswer || isLoading} onClick={handleClick}>Ответить</button>;
};

export default AnswerButton;