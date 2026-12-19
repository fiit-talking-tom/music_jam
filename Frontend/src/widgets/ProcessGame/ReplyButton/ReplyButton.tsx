import styles from "./ReplyButton.module.css";

type Props = {
  disabled: boolean;
  onClick?: () => void;
};

const ReplyButton = ({ disabled, onClick }: Props) => (
  <button
    type="button"
    className={styles.replyBtn}
    onClick={onClick}
    disabled={disabled}
    aria-label="Ответить"
  >
    {[4, 3, 4].map((count, row) => (
      <span key={row} className={styles.row}>
        {Array.from({ length: count }, (_, i) => (
          <span
            key={i}
            className={[
              styles.label,
              row === 1 && i === 1 ? styles.labelAccent : "",
              row === 2 && i > 0 ? styles.labelDesktopHidden : "",
            ].join(" ")}
          >
            ОТВЕТИТЬ
          </span>
        ))}
      </span>
    ))}
  </button>
);

export default ReplyButton;