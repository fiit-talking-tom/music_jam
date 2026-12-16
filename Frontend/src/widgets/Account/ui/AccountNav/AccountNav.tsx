import styles from "./AccountNav.module.css"

export const ACCOUNT_TABS : { id : string, label: string }[] = [
  { id : "packs", label : "Паки" },
  { id : "games", label : "Прошедшие игры"},
  { id : "aboutMe", label : "Обо мне"}
] as const;

export type AccountTabId = (typeof ACCOUNT_TABS)[number]["id"];

type Props = {
  activeTab: AccountTabId;
  onChange: (id: AccountTabId) => void;
};

const AccountNav = ({ activeTab, onChange }: Props) => {
  return (
    <nav className={styles.nav} role="tablist">
      {ACCOUNT_TABS.map((tab) => {
        const isActive = tab.id === activeTab;
        return (
          <button
            key={tab.id}
            type="button"
            role="tab"
            aria-selected={isActive}
            className={`${styles.tab} ${isActive ? styles.active : ""}`}
            onClick={() => onChange(tab.id)}
          >
            {tab.label}
          </button>
        );
      })}
    </nav>
  );
};

export default AccountNav;