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
    {Array.from({ length: 8 }, (_, i) => (
      <span key={i} className={styles.label}>ОТВЕТИТЬ</span>
    ))}
  </button>
);

export default ReplyButton;