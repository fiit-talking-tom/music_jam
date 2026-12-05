import type { Tab } from "@/widgets/ProcessGame/GameNav/modal/types.ts";
import styles from "./GameNav.module.css"

const TABS: { id: Tab; label: string }[] = [
  { id: 'process', label: "Ход игры" },
  { id: 'teams', label: "Команды" },
]

const GameNav = ({ active, onChange } : { active: Tab; onChange: (t: Tab) => void }) => {
  return (
    <div className={styles.nav} role="tablist">
      {TABS.map(({ id, label }) => {
        const isActive = active === id;
        return (
          <button
            key={id}
            type="button"
            role="tab"
            aria-selected={isActive}
            className={`${styles.tab} ${isActive ? styles.active : ""}`}
            onClick={() => onChange(id)}
          >
            {label}
          </button>
        );
      })}
    </div>
  );
};

export default GameNav;