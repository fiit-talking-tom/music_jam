import type { CellStatus } from "@/entities/game";

export type CellView = {
  cost: number;
  category: string;
  questionId: string | null;
  correctAnswer: string | null;
  status: CellStatus;
};

export type RoundView = {
  name: string;
  categories: string[];
  costs: number[];
  questions: CellView[][];
};

export type RoundInfo = {
  name: string;
  started: boolean;
};

export type PackViewState = {
  name: string;
  rounds: RoundView[];
};

export type PackRole = 'host' | 'player' | 'viewer';

export type CellCoords = { round: number; row: number; col: number };

export type CellPatch = {
  correctAnswer?: string;
  state : CellStatus;
}