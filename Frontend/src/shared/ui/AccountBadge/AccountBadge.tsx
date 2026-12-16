import styles from "./AccountBadge.module.css"
import { useNavigate } from "react-router";
import { useEffect, useRef, useState } from "react";
import { useLogout } from "@/features/auth/api/useLogout.ts";

const AccountBadge = ({ userName } : { userName : string}) => {
  const navigate = useNavigate();
  const logout = useLogout();
  const [open, setOpen] = useState(false);
  const rootRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!open) return;

    const handleClickOutside = (e: MouseEvent) => {
      if (rootRef.current && !rootRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    const handleEsc = (e: KeyboardEvent) => {
      if (e.key === "Escape") setOpen(false);
    };

    document.addEventListener("mousedown", handleClickOutside);
    document.addEventListener("keydown", handleEsc);
    return () => {
      document.removeEventListener("mousedown", handleClickOutside);
      document.removeEventListener("keydown", handleEsc);
    };
  }, [open]);

  const handleEnter = () => {
    setOpen(false);
    navigate("/account");
  }

  const handleLogout = () => {
    setOpen(false);
    logout.mutate();
  };

  return (
    <div className={styles.root} ref={rootRef}>
      <div className={styles.profileBadge} onClick={() => setOpen((v) => !v)}>
        <span className={styles.profileBadgeText}>
          {userName}
        </span>
        <span className={styles.profileAvatar}>
        <img src="/IconAccount.svg" alt="AccountBadge" />
      </span>
      </div>
      {open && (
        <div className={styles.dropdown}>
          <button onClick={handleEnter}>
            Личный кабинет
          </button>
          <button className={styles.danger} onClick={handleLogout}>
            Выйти из аккаунта
          </button>
        </div>
      )}
    </div>

  );
};

export default AccountBadge;