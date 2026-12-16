import styles from "./PlayerGamePage.module.css"
import { useState } from "react";
import GameNav from "@/widgets/ProcessGame/GameNav/ui/GameNav.tsx";
import PlayerProcess from "@/widgets/ProcessGame/PlayerProcess/PlayerProcess.tsx";
import Teams from "@/widgets/ProcessGame/Teams/ui/Teams.tsx";
import type { Tab } from "@/widgets/ProcessGame/GameNav/modal/types.ts";

const PlayerGamePage = () => {
  const [activeTab, setActiveTab] = useState<Tab>('process');

  return (
    <div className={styles.page}>
      <GameNav active={activeTab} onChange={setActiveTab} />

      <div className={styles.tabPanel} role="tabpanel" hidden={activeTab !== "process"}>
        <PlayerProcess />
      </div>

      {activeTab === 'teams' && (
        <div className={styles.tabPanel} role="tabpanel">
          <Teams />
        </div>
      )}
    </div>
  );
};

export default PlayerGamePage;