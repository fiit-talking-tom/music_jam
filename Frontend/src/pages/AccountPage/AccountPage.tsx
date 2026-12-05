import AccountNav, { type AccountTabId } from "@/widgets/Account/ui/AccountNav/AccountNav.tsx";
import { useState } from "react";
import AccountContent from "@/widgets/Account/ui/AccountContent/AccountContent.tsx";
import styles from "./AccountPage.module.css"
import Header from "@/widgets/Header/ui/Header.tsx";
import Layout from "@/shared/ui/Layout/Layout.tsx";

const AccountPage = () => {
  const [tab, setTab] = useState<AccountTabId>("packs");

  return (
    <Layout>
      <Header />
      <div className={styles.page}>
        <AccountNav activeTab={tab} onChange={setTab} />
        <AccountContent active={tab} />
      </div>
    </Layout>
  );
};

export default AccountPage;