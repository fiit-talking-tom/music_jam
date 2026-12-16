import styles from "./WaitingRoomStatus.module.css";
import { useNavigate } from "react-router-dom";
import { getErrorMessage } from "@/shared/api/errorMessages.ts";

type Props = {
  error?: unknown;
};

export const WaitingRoomStatus = ({ error }: Props) => {
  const navigate = useNavigate();

  if (error) {
    return (
      <main className={styles.state}>
        <h2>{getErrorMessage(error)}</h2>
        <button type="button" className={styles.back} onClick={() => navigate("/")}>
          На главную
        </button>
      </main>
    );
  }

  return (
    <main className={styles.state}>
      <div className={styles.spinner} role="status" aria-label="Загрузка" />
    </main>
  );
};