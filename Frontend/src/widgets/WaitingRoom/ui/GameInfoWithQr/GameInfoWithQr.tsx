import styles from "./GameInfoWithQr.module.css";
import { useParams } from "react-router-dom";
import { QRCodeSVG } from "qrcode.react";
import { useInviteInfoGame } from "@/entities/game";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";

const QR_SIZE = 400;
const LOGO_SIZE = 72;

export const GameInfoWithQr = () => {
  const { gameId } = useParams<{ gameId: string }>();
  const { data: inviteInfo, error, isLoading, isError } = useInviteInfoGame(gameId ?? "");

  if (isLoading) return <section className={styles.card}>Загрузка…</section>;
  if (isError || !inviteInfo)
    return (
      <section className={styles.card}>
        <h2 className={styles.error}>{getErrorMessage(error)}</h2>
      </section>
    );

  return (
    <section className={styles.card}>
      <div className={styles.qrFrame}>
        <QRCodeSVG
          value={inviteInfo.inviteLink}
          size={QR_SIZE}
          level="Q"
          marginSize={4}
          bgColor="#ffffff"
          fgColor="#111111"
          imageSettings={{
            src: "/Favicon.svg",
            width: LOGO_SIZE,
            height: LOGO_SIZE,
            excavate: true,
          }}
        />
      </div>

      <div className={styles.codeBlock}>
        <span className={styles.codeLabel}>Код игры</span>
        <span className={styles.inviteCode}>{inviteInfo.inviteCode}</span>
      </div>
    </section>
  );
};