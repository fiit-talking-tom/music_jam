import ReactMarkdown from 'react-markdown'
import { useTerms } from "@/entities/agreements/api/agreements.queries.ts";
import remarkGfm from "remark-gfm";
import styles from "./TermsPage.module.css"

const TermsPage = () => {
  const { data : text } = useTerms();

  return (
    <div className={styles.page}>
      <ReactMarkdown remarkPlugins={[remarkGfm]}>
        {text}
      </ReactMarkdown>
    </div>
  );
};

export default TermsPage;