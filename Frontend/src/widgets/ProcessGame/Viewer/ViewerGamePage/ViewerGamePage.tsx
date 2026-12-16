import styles from "./ViewerGamePage.module.css"
import ViewerProcess from "@/widgets/ProcessGame/Viewer/ViewerProcess/ViewerProcess.tsx";
import ViewerTeams from "@/widgets/ProcessGame/Viewer/ViewerTeams/ViewerTeams.tsx";

const ViewerGamePage = () => {
  return (
    <div className={styles.page}>
      <ViewerProcess />
      <ViewerTeams />
    </div>
  );
};

export default ViewerGamePage;