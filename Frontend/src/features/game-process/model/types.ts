import type { RoundDto } from "@/entities/pack";

export type StartRoundResponse = { roundIdx: number; round: RoundDto };          // категории, цены, пустые клетки
export type AnswerResponse = { teamId: string; cost: number; category: string};
export type AcceptResponse = { teamId: string; cost: number; category: string; correctAnswer: string; score: number };
export type RejectResponse = { teamId: string };
export type EditScoreResponse = { teamId: string; score: number };
export type CloseQuestionResponse = { cost: number; category: string; correctAnswer: string };