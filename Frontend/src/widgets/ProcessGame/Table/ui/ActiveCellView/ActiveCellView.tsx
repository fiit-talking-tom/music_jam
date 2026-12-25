import style from "./ActiveCellView.module.css";

const ActiveCellView = () => {
  return (
    <button
      type="button"
      className={style.cell}
    >
      <img className={`${style.wave} ${style.waveLeft}`} src="/LoadingAnimationWaveEqualizer.svg" alt="" />
      <img className={style.play} src="/PlayCircle.svg" alt="" />
      <img className={`${style.wave} ${style.waveRight}`} src="/LoadingAnimationWaveEqualizer.svg" alt="" />
    </button>
  );
};

export default ActiveCellView;