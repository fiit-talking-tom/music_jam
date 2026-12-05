import AccountNav, { type AccountTabId } from "@/widgets/Account/ui/AccountNav/AccountNav.tsx";
import { useState } from "react";
import AccountContent from "@/widgets/Account/ui/AccountContent/AccountContent.tsx";
import styles from "./AccountPage.module.css"
import Header from "@/widgets/Header/ui/Header.tsx";

const AccountPage = () => {
  const [tab, setTab] = useState<AccountTabId>("packs");

  return (
    <div className={styles.page}>
      <Header />
      <AccountNav activeTab={tab} onChange={setTab} />
      <AccountContent active={tab} />
    </div>
  );
};

export default AccountPage;