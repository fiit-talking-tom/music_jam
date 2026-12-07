import { type ReactNode, useEffect } from "react";
import { createPortal } from "react-dom";
import styles from "./Modal.module.css"

type ModalProps = {
  isOpen: boolean;
  title?: string;
  onClose: () => void;
  canClose?: boolean;
  children: ReactNode;
}
const Modal = ({ isOpen, title, onClose, canClose = true, children} : ModalProps) => {
  useEffect(() => {
    if (!isOpen || !canClose) return;
    const onKey = (e: KeyboardEvent) => e.key === 'Escape' && onClose();
    document.addEventListener('keydown', onKey);
    return () => document.removeEventListener('keydown', onKey);
  }, [isOpen, onClose, canClose]);

  if (!isOpen) return null;
  console.log(title)
  return createPortal(
    <div className={styles.overlay} onClick={() => canClose && onClose()}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        {/*{title && <h2>{title}</h2>}*/}
        {children}
      </div>
    </div>,
    document.body,
  );
};

export default Modal;