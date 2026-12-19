import { useState } from "react";
import { ConfirmDialog } from "@/shared/ui/ConfirmDialog/ConfirmDialog";
import styles from "./RoundMenu.module.css";

type Props = {
  roundName: string;
  onEdit: () => void;
  onDelete: () => void;
};

export const RoundMenu = ({ roundName, onEdit, onDelete }: Props) => {
  const [open, setOpen] = useState(false);
  const [confirm, setConfirm] = useState(false);

  return (
    <div className={styles.root}>
      <button className={styles.dots} onClick={() => setOpen(!open)} aria-label="Действия">
        <span />
        <span />
        <span />
      </button>

      {open && (
        <>
          <div className={styles.backdrop} onClick={() => setOpen(false)} />
          <div className={styles.menu}>
            <button className={styles.item} onClick={() => { setOpen(false); onEdit(); }}>
              <img src="/Edit.svg" alt="" /> Редактировать
            </button>
            <button className={`${styles.item} ${styles.danger}`} onClick={() => { setOpen(false); setConfirm(true); }}>
              <img src="/Trash.svg" alt="" /> Удалить
            </button>
          </div>
        </>
      )}

      <ConfirmDialog
        open={confirm}
        title="Удалить раунд?"
        description={`Раунд «${roundName}» будет удалён вместе со всеми вопросами.`}
        isLoading={false}
        onConfirm={() => { onDelete(); setConfirm(false); }}
        onCancel={() => setConfirm(false)}
      />
    </div>
  );
};