import styles from "./AccountBadge.module.css"
import { useNavigate } from "react-router";
import { useState } from "react";
import { useLogout } from "@/features/auth/api/useLogout.ts";

const AccountBadge = () => {
  const navigate = useNavigate();
  const logout = useLogout();
  const [open, setOpen] = useState(false);

  const handleEnter = () => {
    setOpen(false);
    navigate("/account");
  }

  const handleLogout = () => {
    setOpen(false);
    logout.mutate();
  };

  return (
    <div className={styles.root}>
      <div className={styles.profileBadge} onClick={() => setOpen(true)}>
        <span className={styles.profileBadgeText}>Личный кабинет</span>
        <span className={styles.profileAvatar}>
        <img src="/IconAccount.svg" alt="AccountBadge" />
      </span>
      </div>
      {open && (
        <div className={styles.dropdown}>
          <button onClick={handleEnter}>
            Личный кабинет
          </button>
          <button onClick={handleLogout}>Выйти из аккаунта</button>
        </div>
      )}
    </div>

  );
};

export default AccountBadge;