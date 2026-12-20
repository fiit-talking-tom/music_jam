import PackField from "@/widgets/Pack/ui/PackField/PackField.tsx";
import type { Tab } from "@/widgets/Pack/model/types.ts";
import QuestionCreator from "@/widgets/Question/ui/QuestionCreator/QuestionCreator.tsx";
import { useTracks } from "@/features/song/api/api.ts";

const TabContent = ({ active } : {active : Tab}) => {
  const tracks = useTracks();

  return (
    <div
      role="tabpanel"
      id={`tabpanel-${active}`}
      aria-labelledby={`tab-${active}`}
    >
      {active === "questions"
        ? <QuestionCreator {...tracks} />
        : <PackField />}
    </div>
  )
};

export default TabContent;