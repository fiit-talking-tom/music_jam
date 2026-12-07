import styles from './AnswerCardPlayer.module.css';

export interface AnswerCardPlayerProps {
  category: string;
  cost: number;
  requested: string;
  statusText?: string;
  className?: string;
}

export function AnswerCardPlayer({
  category,
  cost,
  requested,
  statusText = 'ВЫ ОТВЕЧАЕТЕ',
  className,
}: AnswerCardPlayerProps) {
  return (
    <section className={[styles.card, className].filter(Boolean).join(' ')}>
      <header className={styles.header}>
        <div className={styles.category}>{category}</div>
        <div className={styles.cost}>{cost}</div>
      </header>

      <div className={styles.body}>
        <div className={styles.info}>
          <div className={styles.toName}>
            <span className={styles.toNameLabel}>Нужно назвать:</span>
            <span className={styles.toNameValue}>{requested}</span>
          </div>

          <div className={styles.panel}>
            <span className={styles.panelLabel}>Отвечает</span>
            <span className={styles.panelStatus}>{statusText}</span>
          </div>
        </div>
      </div>
    </section>
  );
}

export default AnswerCardPlayer;