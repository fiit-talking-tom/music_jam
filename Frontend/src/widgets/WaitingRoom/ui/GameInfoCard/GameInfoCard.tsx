import styles from "./GameInfoCard.module.css";
import { useParams } from "react-router-dom";
import { useInviteInfoGame } from "@/entities/game";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";
import { useState } from "react";

export const GameInfoCard = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { data : inviteInfo, error, isLoading, isError } = useInviteInfoGame(gameId ?? "");
  const [copied, setCopied] = useState<"code" | "player" | "viewer" | null>(null);

  const copy = async (key: "code" | "player" | "viewer", text: string) => {
    await navigator.clipboard?.writeText(text);
    setCopied(key);
    setTimeout(() => setCopied(null), 2000);
  };

  if (isLoading) return <section className={styles.card}>Загрузка…</section>;
  if (isError || !inviteInfo)
    return (
      <section className={styles.errorInfoGame}>
        <h2>{getErrorMessage(error)}</h2>
      </section>
    );

  const playerLink = inviteInfo.inviteLink;
  const viewerLink = inviteInfo.inviteLink;

  return (
    <section className={styles.card}>
      <h2 className={styles.packName}>
        {inviteInfo.packName}
      </h2>

      <div className={styles.codeBlock}>
        <div className={styles.codeHeader}>
          <span className={styles.codeLabel}>Код игры:</span>
          <button
            type="button"
            className={styles.copyCode}
            onClick={() => copy("code", inviteInfo.inviteCode)}
            aria-label="Скопировать код игры"
          >
            <img src={copied === "code" ? "/Check.svg" : "/Copy.svg"} alt="" />
          </button>
        </div>
        <div className={styles.inviteCode}>{inviteInfo.inviteCode}</div>

        <h3 className={styles.shareTitle}>Пригласительные ссылки:</h3>

        <div className={styles.shareButtons}>
          <button
            type="button"
            className={styles.linkButton}
            onClick={() => copy("player", playerLink)}
            aria-label="Скопировать ссылку для участника"
          >
            <span className={styles.linkButtonText}>
              {copied === "player" ? "Скопировано" : "Для участника"}
            </span>
            <img src={copied === "player" ? "/Check.svg" : "/Link.svg"} alt="" />
          </button>

          <button
            type="button"
            className={styles.linkButton}
            onClick={() => copy("viewer", viewerLink)}
            aria-label="Скопировать ссылку для зрителя"
          >
            <span className={styles.linkButtonText}>
              {copied === "viewer" ? "Скопировано" : "Для зрителя"}
            </span>
            <img src={copied === "viewer" ? "/Check.svg" : "/Link.svg"} alt="" />
          </button>
        </div>
      </div>
      <div className={styles.mode}>
        <span className={styles.modeLabel}>Режим игры:</span>
        <div className={styles.modeValue}>
          <span className={styles.modeTitle}>С ведущим</span>
          <span className={styles.modeHint}>
            Игрой управляет ведущий
          </span>
        </div>
      </div>
    </section>
  );
};