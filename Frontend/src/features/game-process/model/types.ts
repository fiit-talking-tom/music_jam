import type { RoundDto } from "@/entities/pack";

export type StartRoundResponse = { roundIdx: number; round: RoundDto };          // категории, цены, пустые клетки
export type AnswerResponse = {
  teamName: string;
  teamId: string;
  cost: number;
  category: string;
  requested: string;
};
export type AcceptResponse = {
  cost: number;
  category: string;
  requested: string;
  correctAnswer: string;
  score: number
  teamName : string;
  teamId: string;
};
export type RejectResponse = {
  cost: number;
  category: string;
  teamName : string;
  teamId: string;
  score : number;
};
export type EditScoreResponse = { teamId: string; score: number };
export type CloseQuestionResponse = { cost: number; category: string; correctAnswer: string };