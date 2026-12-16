import styles from "./HostGamePage.module.css"
import { useState } from "react";
import type { Tab } from "@/widgets/ProcessGame/GameNav/modal/types.ts";
import GameNav from "@/widgets/ProcessGame/GameNav/ui/GameNav.tsx";
import Process from "@/widgets/ProcessGame/Host/Process/ui/Process.tsx";
import Teams from "@/widgets/ProcessGame/Teams/ui/Teams.tsx";

const HostGamePage = () => {
  const [activeTab, setActiveTab] = useState<Tab>('process');
  console.log(activeTab)
  return (
    <div className={styles.page}>
      <GameNav active={activeTab} onChange={setActiveTab} />

      <div className={styles.tabPanel} role="tabpanel" hidden={activeTab !== "process"}>
        <Process />
      </div>

      {activeTab === 'teams' && (
        <div className={styles.tabPanel} role="tabpanel">
          <Teams />
        </div>
      )}
    </div>
  );
};

export default HostGamePage;