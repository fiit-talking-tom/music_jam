import { useRef, useState, type FocusEvent, type KeyboardEvent } from "react";
import styles from "./EditableScore.module.css";

type EditableScoreProps = {
  score: number | string;
  label?: string;
  onChange?: (delta: number) => void | Promise<unknown>;
};

export const EditableScore = ({
                                score,
                                // label = "Изменить баллы",
                                onChange,
                              }: EditableScoreProps) => {
  const [isEditing, setIsEditing] = useState(false);
  const [raw, setRaw] = useState("");
  const [isSaving, setIsSaving] = useState(false);
  const inputRef = useRef<HTMLInputElement>(null);

  const current = Number(score);
  const delta = Number(raw.replace(",", "."));
  const isValid = raw.trim() !== "" && Number.isFinite(delta) && delta !== 0;

  const close = () => {
    setIsEditing(false);
    setRaw("");
  };

  const submit = async () => {
    if (!onChange || !isValid || isSaving) return;
    setIsSaving(true);
    try {
      await onChange(delta);
    } finally {
      setIsSaving(false);
      close();
    }
  };

  const handleKeyDown = (e: KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") submit();
    if (e.key === "Escape") close();
  };

  // закрываем, только если фокус ушёл за пределы всего блока (не на кнопки ✓ / ×)
  const handleBlur = (e: FocusEvent<HTMLDivElement>) => {
    if (!e.currentTarget.contains(e.relatedTarget as Node | null)) close();
  };

  if (isEditing && onChange) {
    return (
      <div className={styles.editor} onBlur={handleBlur}>
        <div className={styles.field}>
          <span className={styles.sign}>±</span>
          <input
            ref={inputRef}
            autoFocus
            className={styles.input}
            type="number"
            inputMode="decimal"
            value={raw}
            placeholder="0"
            aria-label="На сколько изменить баллы"
            disabled={isSaving}
            onChange={(e) => setRaw(e.target.value)}
            onKeyDown={handleKeyDown}
          />
        </div>

        <span className={styles.preview}>
          {isValid && Number.isFinite(current) ? (
            <>
              <span className={styles.previewOld}>{current}</span>
              <span className={styles.arrow}>→</span>
              <b className={delta > 0 ? styles.plus : styles.minus}>
                {current + delta}
              </b>
            </>
          ) : (
            <span className={styles.previewOld}>{score}</span>
          )}
        </span>

        <button
          type="button"
          className={`${styles.actionButton} ${styles.confirm}`}
          onClick={submit}
          disabled={!isValid || isSaving}
          title="Применить"
          aria-label="Применить"
        >
          ✓
        </button>
        <button
          type="button"
          className={styles.actionButton}
          onClick={close}
          disabled={isSaving}
          title="Отмена"
          aria-label="Отмена"
        >
          ×
        </button>
      </div>
    );
  }

  return (
    <div className={styles.root}>
      <span className={styles.score}>{score}</span>
      {/*{onChange && (*/}
      {/*  <button*/}
      {/*    type="button"*/}
      {/*    className={styles.iconButton}*/}
      {/*    onClick={() => setIsEditing(true)}*/}
      {/*    title={label}*/}
      {/*    aria-label={label}*/}
      {/*  >*/}
      {/*    <img className={styles.icon} src="/Edit.svg" alt="" />*/}
      {/*  </button>*/}
      {/*)}*/}
    </div>
  );
};