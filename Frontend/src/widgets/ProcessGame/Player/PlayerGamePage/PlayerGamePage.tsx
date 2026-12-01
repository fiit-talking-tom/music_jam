import styles from "./PlayerGamePage.module.css"
import Table from "@/widgets/ProcessGame/Table/ui/Table/Table.tsx";
import { usePackViewContext } from "@/widgets/ProcessGame/Table/modal/PackViewContext.tsx";
import { useEffect } from "react";
import { useSignalR } from "@/features/signalr-connection";
import type { AskAnswerResponse } from "@/features/game-process/api/useAskQuestion.ts";

const PlayerGamePage = () => {
  const { pack } = usePackViewContext();
  const { connection } = useSignalR();

  useEffect(() => {
    if (!connection) return;
    console.log("Зашёл ебать");
    const handleAskQuestion = (response: AskAnswerResponse) => {
      alert(2)
      console.log("Зашёл ебать2");
      console.log(response);
    };

    connection.on("AskAnswer", console.log );

    return () => {
      connection.off("AskAnswer", handleAskQuestion);
    };
  }, [connection]);

  return (
    <div className={styles.page}>
      <div className={styles.packName}>
        <span className={styles.title}>
          {pack.name}
        </span>
      </div>
      <div className={styles.game}>
        <button className={styles.replyBtn}>
          {Array.from({ length: 8 }, (_, i) => (
            <span key={i} className={styles.label}>ОТВЕТИТЬ</span>
          ))}
        </button>
        <Table/>
      </div>
    </div>
  );
};

export default PlayerGamePage;