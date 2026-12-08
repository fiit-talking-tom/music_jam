import styles from "./GameInfoCard.module.css";
import { useParams } from "react-router-dom";
import { useInviteInfoGame } from "@/entities/game";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";

export const GameInfoCard = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { data : inviteInfo, error, isLoading, isError } = useInviteInfoGame(gameId ?? "");
  const copy = (text: string) => {
    navigator.clipboard?.writeText(text);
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
            onClick={() => copy(inviteInfo.inviteCode)}
            aria-label="Скопировать код игры"
          >
            <img src="/Copy.svg" alt="Скопировать код игры"/>
          </button>
        </div>
        <div className={styles.inviteCode}>{inviteInfo.inviteCode}</div>

        <h3 className={styles.shareTitle}>Или поделиться ссылкой</h3>

        <div className={styles.shareButtons}>
          <button
            type="button"
            className={styles.linkButton}
            onClick={() => copy(playerLink)}
            aria-label="Скопировать ссылку для участника"
          >
            <span className={styles.linkButtonText}>Для участника</span>
            <img src="/Link.svg" alt="Ссылка для участника" />
          </button>

          <button
            type="button"
            className={styles.linkButton}
            onClick={() => copy(viewerLink)}
            aria-label="Скопировать ссылку для наблюдателя"
          >
            <span className={styles.linkButtonText}>Для наблюдателя</span>
            <img src="/Link.svg" alt="Ссылка для зрителя" />
          </button>
        </div>
      </div>
      <div className={styles.mode}>
        <span className={styles.modeLabel}>Режим игры:</span>
        <div className={styles.modeValue}>
          <span className={styles.modeTitle}>С ведущим</span>
          <span className={styles.modeHint}>Ведущий управляет ходом игры</span>
        </div>
      </div>
    </section>
  );
};