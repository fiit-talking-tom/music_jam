import ReactMarkdown from 'react-markdown'
import { usePrivacyPolicy } from "@/entities/agreements/api/agreements.queries.ts";
import remarkGfm from "remark-gfm";
import styles from "./PrivacyPolicy.module.css"

const PrivacyPolicyPage = () => {
  const { data : text } = usePrivacyPolicy()

  return (
    <div className={styles.page}>
      <ReactMarkdown remarkPlugins={[remarkGfm]}>
        {text}
      </ReactMarkdown>
    </div>
  );
};

export default PrivacyPolicyPage;