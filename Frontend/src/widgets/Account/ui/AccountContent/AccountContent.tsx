import type { AccountTabId } from "@/widgets/Account/ui/AccountNav/AccountNav.tsx";
import GameCardList from "@/widgets/Account/ui/GameCardList/GameCardList.tsx";
import PackCardList from "@/widgets/PackCardList/PackCardList.tsx";
import AboutMe from "@/widgets/Account/ui/AboutMe/AboutMe.tsx";
import styles from "./AccountContent.module.css"

const AccountContent = ({ active } : { active : AccountTabId}) => {
  return (
    <div
      role="tabpanel"
      id={`tabpanel-${active}`}
      aria-labelledby={`tab-${active}`}
      className={styles.content}
    >
      {active === "packs" && <PackCardList />}
      {active === "games" &&  <GameCardList />}
      {active === "aboutMe" && <AboutMe />}
    </div>
  );
};

export default AccountContent;