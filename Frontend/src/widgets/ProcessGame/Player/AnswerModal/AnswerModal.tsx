// import Modal from "@/shared/ui/Modal/Modal";
// import AnswerCardPlayer from "@/widgets/ProcessGame/Player/AnswerCardPlayer/AnswerCardPlayer";
// // import type { AnswerEvent } from "@/features/game-process/api/useAnswer.ts";
//
// type AnswerModalProps = {
//   event: AnswerEvent | null;
//   teamName: string;
//   onClose: () => void;
// };
//
// const AnswerModal = ({
//   event,
//   teamName,
//   onClose,
// }: AnswerModalProps) => {
//   if (!event || event.type !== "answer") return null;
//
//   return (
//     <Modal
//       isOpen
//       title=""
//       onClose={onClose}
//       canClose={false}
//     >
//       <AnswerCardPlayer
//         category={event.category}
//         cost={event.cost}
//         requested={event.requested}
//         statusText={`${teamName} ОТВЕЧАЕТ`}
//       />
//     </Modal>
//   );
// };
//
// export default AnswerModal;