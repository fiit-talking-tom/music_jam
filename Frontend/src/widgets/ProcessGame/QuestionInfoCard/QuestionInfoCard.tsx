import styles from "./QuestionInfoCard.module.css";


type QuestionInfoCardProps = {
  gameId: string;
  cost: number;
  category: string;
};

const QuestionInfoCard = ({ gameId, cost, category } : QuestionInfoCardProps) => {
  return (
    <div className={styles.wrapper} data-game-id={gameId}>
      <article className={styles.card}>
        <img src="/Info.svg" alt="" className={styles.icon} />

        <div className={styles.text}>
          <p className={styles.player}>Играет</p>
          <p className={styles.question}>
            {category} за <span className={styles.cost}>{cost}</span>
          </p>
        </div>
      </article>
    </div>
  );
};

export default QuestionInfoCard;