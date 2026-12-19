import styles from "./PlayerGamePage.module.css"
import { useState } from "react";
import GameNav from "@/widgets/ProcessGame/GameNav/ui/GameNav.tsx";
import PlayerProcess from "@/widgets/ProcessGame/PlayerProcess/PlayerProcess.tsx";
import Teams from "@/widgets/ProcessGame/Teams/ui/Teams.tsx";
import type { Tab } from "@/widgets/ProcessGame/GameNav/modal/types.ts";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { useParams } from "react-router-dom";
import { useCheckRole } from "@/features/auth/api/useCheckRole.ts";
import type { TeamRating } from "@/entities/team";
import { useKicked } from "@/features/join-game/api/useKicked.ts";
import QuestionInfoCard from "@/widgets/ProcessGame/QuestionInfoCard/QuestionInfoCard.tsx";
import { usePlayerGame } from "@/features/game-process/api/usePlayerGame.ts";
import { MobileTeamCard } from "@/widgets/ProcessGame/Player/MobileTeamCard/MobileTeamCard.tsx";

const pluralRules = new Intl.PluralRules("ru-RU");

const getScoreWord = (score: number) => {
  const forms: Record<Intl.LDMLPluralRule, string> = {
    zero: "баллов",
    one: "балл",
    two: "балла",
    few: "балла",
    many: "баллов",
    other: "баллов",
  };

  return forms[pluralRules.select(score)];
};

const getTeamResult = (rating: TeamRating[], teamId?: string | null) : { score : number, place : number} | null => {
  const team = rating.find(t => t.teamId === teamId);

  if (!team) return null;

  const place = rating.findIndex(t => t.teamId === teamId) + 1;

  return {
    score: team.score,
    place,
  };
};

const PlayerGamePage = () => {
  const { gameId } = useParams();
  const { rating } = usePackViewContext();
  const [activeTab, setActiveTab] = useState<Tab>('process');
  const { data : role } = useCheckRole(gameId!);
  const { question } = usePlayerGame();

  useKicked();

  const teamResult = getTeamResult(rating, role?.teamId);

  const myScore = teamResult?.score ?? 0;
  const myPlace = teamResult?.place ?? "-";

  return (
    <div className={styles.page}>
      <div className={styles.cardQuestion}>
        {question && <QuestionInfoCard {...question} />}
      </div>
      <div className={styles.options}>
        <GameNav active={activeTab} onChange={setActiveTab} />
        <span className={styles.myScore}>
          <span className={styles.scoreValue}>{myScore}</span>{" "}
          {getScoreWord(myScore)} ({myPlace} место)
        </span>
      </div>

      <div className={styles.tabPanel} role="tabpanel" hidden={activeTab !== "process"}>
        <PlayerProcess />
      </div>

      {activeTab === 'teams' && (
        <div className={styles.tabPanel} role="tabpanel">
          <Teams />
        </div>
      )}
      <div className={styles.scoreMyCommand}>
        <MobileTeamCard
          teamName={role!.teamName || ""}
          score={myScore}
          scoreWord={getScoreWord(myScore)}
          place={myPlace}
        />
      </div>
    </div>
  );
};

export default PlayerGamePage;